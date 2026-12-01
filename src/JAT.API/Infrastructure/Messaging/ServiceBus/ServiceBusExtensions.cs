using Azure.Identity;
using Azure.Messaging.ServiceBus;
using JAT.API.Infrastructure.Messaging.Abstractions;
using Microsoft.Extensions.Options;

namespace JAT.API.Infrastructure.Messaging.ServiceBus
{
    public static class ServiceBusExtensions
    {
        public static IMessagingBuilder UseServiceBus(
            this IMessagingBuilder builder)
        {
            var services = builder.Services;

            services.AddOptions<ServiceBusOptions>()
                .BindConfiguration(ServiceBusOptions.Section)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<ServiceBusClient>(sp =>
            {
                var options = sp.GetRequiredService<IOptions<ServiceBusOptions>>();
                var creds = new DefaultAzureCredential();

                return new ServiceBusClient(options.Value.Namespace, creds);
            });

            return builder;
        }
    }
}
