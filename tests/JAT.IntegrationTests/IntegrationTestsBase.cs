using JAT.IntegrationTests.Auth;
using System;
using System.Collections.Generic;
using System.Net.Http.Headers;
using System.Text;

namespace JAT.IntegrationTests
{
    [CollectionDefinition("Integration")]
    public class IntegrationConnection : ICollectionFixture<CustomWebApplicationFactory>;

    [Collection("Integration")]
    public abstract class IntegrationTestsBase(CustomWebApplicationFactory factory) : IAsyncLifetime
    {
        private HttpClient? _httpClient; 
        protected CustomWebApplicationFactory Factory => factory;
        private Guid CurrentUserId => TestAuthHandler.DefaultUserId;
        protected HttpClient HttpClient => _httpClient ?? CreateClientFor(CurrentUserId);
        protected HttpClient CreateAnonymousClient() => factory.CreateClient();

        protected HttpClient CreateClientFor(Guid userId)
        {
            var client = factory.CreateClient();
            client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(TestAuthHandler.Scheme, userId.ToString());
            return client;
        }

        public async ValueTask InitializeAsync()
        {
            await Factory.ResetAsync();
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }
    }
}
