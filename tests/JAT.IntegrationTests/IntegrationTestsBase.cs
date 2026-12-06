using System;
using System.Collections.Generic;
using System.Text;

namespace JAT.IntegrationTests
{
    [CollectionDefinition("Integration")]
    public class IntegrationConnection : ICollectionFixture<CustomWebApplicationFactory>;

    [Collection("Integration")]
    public abstract class IntegrationTestsBase(CustomWebApplicationFactory factory) : IAsyncLifetime
    {
        protected CustomWebApplicationFactory Factory => factory;
        protected HttpClient HttpClient => factory.CreateClient();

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
