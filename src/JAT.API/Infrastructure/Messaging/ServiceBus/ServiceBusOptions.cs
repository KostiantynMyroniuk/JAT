namespace JAT.API.Infrastructure.Messaging.ServiceBus
{
    public class ServiceBusOptions
    {
        public static readonly string Section = "Azure:ServiceBus";
        public required string Namespace { get; init; }
    }
}
