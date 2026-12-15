using JAT.API.Domain.Entities;
using JAT.API.Features.UserProfiles.Dtos;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Net.Http.Json;

namespace JAT.IntegrationTests.Features.UserProfiles.Queries
{
    public class GetUserProfileTests(
        CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
    {
        private readonly CancellationToken ct = TestContext.Current.CancellationToken;

        [Fact]
        public async Task GetUserProfile_ReturnCurrentUserProfile()
        {
            var userId = TestAuthHandler.DefaultUserId;

            var profile = UserProfile.Create(
                userId,
                "Test",
                "example@gmail.com");

            await using (var scope = Factory.Services.CreateAsyncScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.UserProfiles.Add(profile);
                await context.SaveChangesAsync(ct);
            }

            var result = await HttpClient.GetAsync("/api/v1/profile", ct);
            result.EnsureSuccessStatusCode();

            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            var dto = await result.Content.ReadFromJsonAsync<UserProfileDto>(ct);

            Assert.NotNull(dto);
            Assert.Equal(profile.Username, dto.Username);
            Assert.Equal(profile.Email, dto.Email);
        }
    }
}
