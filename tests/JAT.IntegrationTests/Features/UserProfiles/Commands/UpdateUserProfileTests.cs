using JAT.API.Domain.Entities;
using JAT.API.Features.UserProfiles.Commands.UpdateUserProfile;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace JAT.IntegrationTests.Features.UserProfiles.Commands
{
    public class UpdateUserProfileTests(
        CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
    {
        private const string Url = "/api/v1/profile";
        private readonly CancellationToken ct = TestContext.Current.CancellationToken;

        [Fact]
        public async Task UpdateUserProfile_WithValidData_UpdatesProfileAndReturnsNoContent()
        {
            var profile = UserProfile.Create(
                TestAuthHandler.DefaultUserId, "Username", "example@gmail.com");

            await SeedAsync(profile);

            var request = new UpdateUserProfileRequest("NewUsername", "newemail@gmail.com");
            var result = await HttpClient.PutAsJsonAsync(Url, request, ct);

            Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);

            await using var testScope = Factory.Services.CreateAsyncScope();
            var testContext = testScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var newProfile = await testContext.UserProfiles
                .AsNoTracking()
                .SingleOrDefaultAsync(p => p.Id == profile.Id, ct);

            Assert.NotNull(newProfile);
            Assert.Equal(request.Username, newProfile.Username);
            Assert.Equal(request.Email, newProfile.Email);
        }

        [Fact]
        public async Task UpdateUserProfile_WhenEmailIsTaken_ReturnsConflict()
        {
            var profile = UserProfile.Create(
                TestAuthHandler.DefaultUserId, "Username", "example@gmail.com");
            var anotherProfile = UserProfile.Create(
                Guid.NewGuid(), "OtherUser", "taken@gmail.com");

            await SeedAsync(profile, anotherProfile);

            var request = new UpdateUserProfileRequest("NewUsername", anotherProfile.Email);
            var response = await HttpClient.PutAsJsonAsync(Url, request, ct);
            
            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);

            await using var scope = Factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var unchanged = await context.UserProfiles
                .AsNoTracking()
                .SingleAsync(p => p.Id == profile.Id, ct);

            Assert.Equal("Username", unchanged.Username);
            Assert.Equal("example@gmail.com", unchanged.Email);
        }

        [Fact]
        public async Task UpdateUserProfile_WhenProfileNotExist_ReturnsNotFound()
        {
            var request = new UpdateUserProfileRequest("NewUsername", "newemail@gmail.com");
            var response = await HttpClient.PutAsJsonAsync(Url, request, ct);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Theory]
        [InlineData("", "example@gmail.com")]
        [InlineData("Username", "invalidEmail.com")]
        public async Task UpdateUserProfile_WithInvalidData_ReturnsBadRequest(
            string username, string email)
        {
            var profile = UserProfile.Create(
                TestAuthHandler.DefaultUserId, "Username", "example@gmail.com");

            await SeedAsync(profile);

            var request = new UpdateUserProfileRequest(username, email);
            var response = await HttpClient.PutAsJsonAsync(Url, request, ct);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        private async Task SeedAsync(params UserProfile[] profiles)
        {
            await using var scope = Factory.Services.CreateAsyncScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.UserProfiles.AddRange(profiles);
            await context.SaveChangesAsync(ct);
        }
    }
}
