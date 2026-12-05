namespace JAT.API.Infrastructure.Messaging.ServiceBus
{
    public class ServiceBusOptions
    {
        public static readonly string Section = "Azure:ServiceBus";
        public string? ConnectionString { get; init; }
        public required string Namespace { get; init; }
    }
}
