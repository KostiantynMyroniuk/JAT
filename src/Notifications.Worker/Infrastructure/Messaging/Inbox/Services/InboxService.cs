using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Notifications.Worker.Infrastructure.Messaging.Inbox.Models;
using Notifications.Worker.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notifications.Worker.Infrastructure.Messaging.Inbox.Services
{
    internal class InboxService(
        ApplicationDbContext context,
        ILogger<InboxService> logger)
    {
        public async Task<bool> TryAddAsync(Guid messageId, CancellationToken ct)
        {
            context.Set<InboxMessage>()
                .Add(new InboxMessage
                {
                    MessageId = messageId,
                    ProcessedAt = DateTime.UtcNow
                });

            try
            {
                await context.SaveChangesAsync(ct);
                return true;
            }
            catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
            {
                logger.LogInformation("Message with id: {MessageId} already processed", messageId);
                return false;
            }

        }
    }
}
