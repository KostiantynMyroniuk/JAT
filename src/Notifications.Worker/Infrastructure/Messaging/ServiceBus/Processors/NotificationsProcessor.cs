using Azure.Messaging.ServiceBus;
using Notifications.Worker.Infrastructure.Messaging.Inbox.Services;
using Notifications.Worker.Infrastructure.Messaging.ServiceBus.Dispatcher;
using Notifications.Worker.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Notifications.Worker.Infrastructure.Messaging.ServiceBus.Processors
{
    public class NotificationsProcessor(
        ServiceBusClient serviceBusClient,
        HandlerDispatcher handlerDispatcher,
        IServiceScopeFactory serviceScopeFactory,
        ILogger<NotificationsProcessor> logger) : BackgroundService
    {
        private ServiceBusProcessor? _processor;

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _processor = serviceBusClient.CreateProcessor("interviews", "notifications", new ServiceBusProcessorOptions
            {
                MaxConcurrentCalls = 5,
                AutoCompleteMessages = true,
                MaxAutoLockRenewalDuration = TimeSpan.FromMinutes(5)
            });

            _processor.ProcessMessageAsync += OnMessageAsync;
            _processor.ProcessErrorAsync += OnErrorAsync;

            await _processor.StartProcessingAsync(stoppingToken);

            try { await Task.Delay(Timeout.Infinite, stoppingToken); }
            catch(OperationCanceledException) { }

            await _processor.StopProcessingAsync();
        }

        private async Task OnMessageAsync(ProcessMessageEventArgs args)
        {
            var msg = args.Message;
            var ct = args.CancellationToken;

            if (!Guid.TryParse(msg.MessageId, out var messageId))
            {
                await args.DeadLetterMessageAsync(msg, "Invalid MessageId", msg.MessageId, ct);
                return;
            }

            await using var scope = serviceScopeFactory.CreateAsyncScope();
            var inboxService = scope.ServiceProvider.GetRequiredService<InboxService>();

            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            await using var transaction = await context.Database.BeginTransactionAsync(ct);

            if (!await inboxService.TryAddAsync(messageId, ct))
            {
                logger.LogInformation("Duplicate message: {MessageId} skipped", messageId);
                return;
            }

            var handled = await handlerDispatcher.DispatchAsync(
                msg.Subject,
                msg.Body,
                scope.ServiceProvider,
                args.CancellationToken);

            if (!handled)
            {
                await args.DeadLetterMessageAsync(
                    msg, "Unknown subject", msg.Subject, ct);

                return;
            }

            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);
        }

        private Task OnErrorAsync(ProcessErrorEventArgs args)
        {
            logger.LogError(args.Exception, "ServiceBus error. Source={Source}, Entity={Entity}",
                args.ErrorSource, args.EntityPath);

            return Task.CompletedTask;
        }
    }
}
