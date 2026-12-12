using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Authorization.Infrastructure;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace JAT.IntegrationTests.Features.Auth
{
    public class AnonymousAccessTests(CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
    {
        private CancellationToken ct => TestContext.Current.CancellationToken;

        [Fact]
        public async Task FallbackPolicy_RequiresAuthenticatedUser()
        {
            var policyProvider = Factory.Services.GetRequiredService<IAuthorizationPolicyProvider>();

            var policy = await policyProvider.GetFallbackPolicyAsync();

            Assert.NotNull(policy);
            Assert.Contains(policy.Requirements, r => r is DenyAnonymousAuthorizationRequirement);
        }

        [Theory]
        [InlineData("GET", "/api/v1/applications")]
        [InlineData("GET", "/api/v1/applications/{id}")]
        [InlineData("POST", "/api/v1/applications")]
        [InlineData("PUT", "/api/v1/applications/{id}/tags")]
        [InlineData("DELETE", "/api/v1/applications/{id}")]
        public async Task ProtectedEndpoints_WithoutToken_ReturnsUnauthorized(string method, string route)
        {
            var url = route.Replace("{id}", Guid.NewGuid().ToString());

            using var request = new HttpRequestMessage(new HttpMethod(method), url);

            var response = await CreateAnonymousClient()
                .SendAsync(request, ct);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task HealthEndpoints_WithoutToken_IsAccessible()
        {
            var liveResponseTask = CreateAnonymousClient().GetAsync("/health/live", ct);
            var readyResponseTask = CreateAnonymousClient().GetAsync("/health/ready", ct);

            await Task.WhenAll(liveResponseTask, readyResponseTask);

            var liveResponse = await liveResponseTask;
            var readyResponse = await readyResponseTask;

            Assert.Equal(HttpStatusCode.OK, liveResponse.StatusCode);
            Assert.Equal(HttpStatusCode.OK, readyResponse.StatusCode);
        }
    }
}
