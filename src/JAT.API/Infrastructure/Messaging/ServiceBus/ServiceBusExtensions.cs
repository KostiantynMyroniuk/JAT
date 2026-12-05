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
                var opt = sp.GetRequiredService<IOptions<ServiceBusOptions>>();

                if (!string.IsNullOrWhiteSpace(opt.Value.ConnectionString))
                    return new ServiceBusClient(opt.Value.ConnectionString);

                return new ServiceBusClient(
                    opt.Value.Namespace,
                    new DefaultAzureCredential());
            });

            return builder;
        }
    }
}
