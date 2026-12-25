using Azure.Identity;
using Azure.Messaging.ServiceBus;
using JAT.Shared.Events;
using Microsoft.Extensions.Options;
using Notifications.Worker.Common.Messaging;
using Notifications.Worker.Features.Interviews;
using Notifications.Worker.Infrastructure.Messaging.Inbox.Services;
using Notifications.Worker.Infrastructure.Messaging.ServiceBus;
using Notifications.Worker.Infrastructure.Messaging.ServiceBus.Dispatcher;
using Notifications.Worker.Infrastructure.Messaging.ServiceBus.Processors;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Notifications.Worker.Infrastructure.Messaging
{
    public static class MessagingExtensions
    {
        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

        public static IServiceCollection AddEventHandler<TEvent, THandler>(
            this IServiceCollection services,
            string subject) where THandler : class, IEventHandler<TEvent>
        {
            services.AddScoped<IEventHandler<TEvent>, THandler>();

            services.AddSingleton(new EventRoute(subject, (sp, body, ct) =>
                sp.GetRequiredService<IEventHandler<TEvent>>()
                    .HandleAsync(body.ToObjectFromJson<TEvent>(Json)!, ct)));

            return services;
        }

        public static IServiceCollection AddServiceBusConfigurations(
            this IServiceCollection services)
        {
            services.AddOptions<ServiceBusOptions>()
                .BindConfiguration(ServiceBusOptions.Section)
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

            services.AddHostedService<NotificationsProcessor>();

            services.AddSingleton<HandlerDispatcher>();

            services.AddScoped<InboxService>();

            services.AddEventHandler<InterviewCreatedEvent, InterviewCreatedEventHandler>(typeof(InterviewCreatedEvent).Name);

            return services;
        }
    }
}
