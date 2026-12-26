using JAT.API.Common.Abstractions;
using JAT.API.Infrastructure.Messaging.Abstractions;
using JAT.API.Infrastructure.Messaging.Outbox.Models;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using OpenTelemetry;

namespace JAT.API.Infrastructure.Messaging.Outbox
{
    public class OutboxProcessor<TContext>(
        IServiceScopeFactory scopeFactory,
        IMessageTransport messageTransport,
        IOptions<OutboxOptions> options,
        ILogger<OutboxProcessor<TContext>> logger) : BackgroundService where TContext : DbContext
    {
        private readonly OutboxOptions _opt = options.Value;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            using var timer = new PeriodicTimer(_opt.PollingInterval);

            try
            {
                do
                {
                    try
                    {
                        while (await ProcessBatchAsync(stoppingToken) == _opt.BatchSize) { }
                    }
                    catch (Exception ex) when (!stoppingToken.IsCancellationRequested)
                    {
                        logger.LogError(ex, "Outbox batch failed");
                    }
                }
                while (await timer.WaitForNextTickAsync(stoppingToken));
            }
            catch (OperationCanceledException) { }
        }

        private async Task<int> ProcessBatchAsync(CancellationToken ct)
        {
            using var scope = scopeFactory.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<TContext>();

            var now = DateTime.UtcNow;
            var outboxMessages = new List<OutboxMessage>();

            using (SuppressInstrumentationScope.Begin())
            {
                outboxMessages = await context.Set<OutboxMessage>()
                    .Where(m => m.ProcessedAt == null && m.Attempts < 5)
                    .OrderBy(m => m.OccuredAt)
                    .Take(_opt.BatchSize)
                    .ToListAsync(ct);
            }

            var sent = 0;

            foreach (var message in outboxMessages)
            {
                if (ct.IsCancellationRequested)
                    break;

                try
                {
                    await messageTransport.SendAsync(
                        new OutboundMessage(
                            message.Id,
                            message.Type,
                            message.Payload),
                        ct);

                    message.ProcessedAt = now;
                    message.Error = null;
                    sent++;
                }
                catch (Exception ex) when (ex is not OperationCanceledException || !ct.IsCancellationRequested)
                {
                    message.Attempts++;
                    message.Error = ex.Message;
                    logger.LogError(ex, "Failed to publish outbox message {Id}", message.Id);
                }
            }

            await context.SaveChangesAsync(CancellationToken.None);

            return sent;
        }
    }
}
