using Microsoft.EntityFrameworkCore;
using Notifications.Worker.Infrastructure.Messaging.Inbox.Models;
using Notifications.Worker.Infrastructure.Messaging.Inbox.Tables;

namespace Notifications.Worker.Infrastructure.Persistence
{
    internal class ApplicationDbContext(DbContextOptions options) : DbContext(options)
    {
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("jat");
            modelBuilder.AddInboxEntities();
        }
    }
}
