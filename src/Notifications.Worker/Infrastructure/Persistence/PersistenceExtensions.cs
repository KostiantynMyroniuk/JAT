using Microsoft.EntityFrameworkCore;

namespace Notifications.Worker.Infrastructure.Persistence
{
    internal static class PersistenceExtensions
    {
        public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("NotificationWorkerDb") 
                    ?? throw new InvalidOperationException("Connection string 'NotificationWorkerDb' not configured.")));

            return services;
        }
    }
}
