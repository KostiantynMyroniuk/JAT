using JAT.API.Common.Abstractions;
using JAT.API.Infrastructure.Messaging.Abstractions;
using JAT.API.Infrastructure.Messaging.Publishing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace JAT.API.Infrastructure.Messaging.Outbox
{
    public static class OutboxExtensions
    {
        public static IMessagingBuilder AddOutbox<TContext>(
            this IMessagingBuilder builder,
            Action<OutboxOptions>? configure = null) where TContext : DbContext
        {
            var services = builder.Services;

            var options = services.AddOptions<OutboxOptions>()
                .BindConfiguration(OutboxOptions.Section)
                .ValidateDataAnnotations()
                .ValidateOnStart();

            if (configure != null)
                options.Configure(configure);

            services.Replace(ServiceDescriptor.Scoped<IEventPublisher, OutboxEventPublisher>());
            services.AddHostedService<OutboxProcessor<TContext>>();

            return builder;
        }
    }
}
