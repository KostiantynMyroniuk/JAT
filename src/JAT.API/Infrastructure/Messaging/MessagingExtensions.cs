using Azure.Identity;
using Azure.Messaging.ServiceBus;
using JAT.API.Common.Abstractions;
using JAT.API.Infrastructure.Messaging.Abstractions;
using JAT.API.Infrastructure.Messaging.Publishing;
using JAT.API.Infrastructure.Messaging.Routing;
using JAT.API.Infrastructure.Messaging.ServiceBus;

namespace JAT.API.Infrastructure.Messaging
{
    public static class MessagingExtensions
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            Action<IMessagingBuilder> configure)
        {
            services.AddOptions<EventDestinationOptions>()
                .BindConfiguration(EventDestinationOptions.Section)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            services.AddSingleton<IEventDestinationResolver, EventDestinationResolver>();
            services.AddSingleton<IMessageTransport, ServiceBusMessageTransport>();

            configure(new MessagingBuilder(services));

            services.AddSingleton<IEventPublisher, DirectEventPublisher>();

            return services;
        }
    }
}
