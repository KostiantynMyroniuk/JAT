using Azure.Monitor.OpenTelemetry.AspNetCore;
using OpenTelemetry.Resources;

namespace JAT.API.Extensions
{
    public static class OpenTelemetryExtensions
    {
        public static IServiceCollection AddTelemetry(this IServiceCollection services)
        {
            services.AddOpenTelemetry()
                .UseAzureMonitor()
                .ConfigureResource(r => r.AddService("JAT"));

            return services;
        }
    }
}
