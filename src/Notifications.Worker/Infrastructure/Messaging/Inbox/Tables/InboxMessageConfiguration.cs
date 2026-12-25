using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Notifications.Worker.Infrastructure.Messaging.Inbox.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Notifications.Worker.Infrastructure.Messaging.Inbox.Tables
{
    internal class InboxMessageConfiguration : IEntityTypeConfiguration<InboxMessage>
    {
        public void Configure(EntityTypeBuilder<InboxMessage> builder)
        {
            builder.ToTable("InboxMessages");
            builder.HasKey(i => i.MessageId);
        }
    }
}
