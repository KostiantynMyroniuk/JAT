using JAT.API.Infrastructure.Messaging.Abstractions;

namespace JAT.API.Infrastructure.Messaging
{
    public class MessagingBuilder(IServiceCollection services) : IMessagingBuilder
    {
        public IServiceCollection Services => services;
    }
}
