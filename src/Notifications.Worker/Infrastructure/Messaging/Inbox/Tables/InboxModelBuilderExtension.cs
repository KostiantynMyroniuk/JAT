using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notifications.Worker.Infrastructure.Messaging.Inbox.Tables
{
    internal static class InboxModelBuilderExtension
    {
        public static ModelBuilder AddInboxEntities(this ModelBuilder builder)
        {
            builder.ApplyConfiguration(new InboxMessageConfiguration());

            return builder;
        }
    }
}
