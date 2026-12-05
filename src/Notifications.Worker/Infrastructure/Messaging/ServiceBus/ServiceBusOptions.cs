using System;
using System.Collections.Generic;
using System.Text;

namespace Notifications.Worker.Infrastructure.Messaging.ServiceBus
{
    public class ServiceBusOptions
    {
        public static readonly string Section = "Azure:ServiceBus";
        public string? ConnectionString { get; init; }
        public required string Namespace { get; init; }
    }
}
