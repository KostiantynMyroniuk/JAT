using System.Net;
using System.Net.Http.Json;
using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Features.Interviews.Commands.CreateInterview;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace JAT.IntegrationTests.Features.Interviews.Commands;

public class CreateInterviewTests(
    CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
{
    private readonly CancellationToken ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task CreateInterview_WithValidData_ReturnsCreated()
    {
        var userId = TestAuthHandler.DefaultUserId;

        var application = new JobApplication
        {
            UserId = userId,
            Title = "Backend Engineer",
            Status = JobApplicationStatus.Applied
        };

        var profile = UserProfile.Create(
            TestAuthHandler.DefaultUserId,
            "DefaultUser",
            "defaultuser@gmail.com");

        await using (var arrangeScope = Factory.Services.CreateAsyncScope())
        {
            var context = arrangeScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.JobApplications.Add(application);
            context.UserProfiles.Add(profile);
            await context.SaveChangesAsync(ct);
        }

        var request = new CreateInterviewRequest(
            JobApplicationId: application.Id,
            InterviewType: InterviewType.Technical,
            ScheduledAt: DateTimeOffset.UtcNow.AddDays(2),
            Location: "Google Meet",
            Notes: "System design round");

        var response = await HttpClient.PostAsJsonAsync("/api/v1/interviews", request, ct);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var location = response.Headers.Location;
        Assert.NotNull(location);

        var id = Guid.Parse(location.Segments.Last());

        await using var assertScope = Factory.Services.CreateAsyncScope();
        var assertContext = assertScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var created = await assertContext.Interviews
            .IgnoreQueryFilters()
            .AsNoTracking()
            .FirstOrDefaultAsync(i => i.Id == id, ct);

        Assert.NotNull(created);
        Assert.Equal(application.Id, created.JobApplicationId);
        Assert.Equal(InterviewType.Technical, created.InterviewType);
        Assert.Equal("Google Meet", created.Location);
    }

    [Fact]
    public async Task CreateInterview_WhenApplicationDoesNotExist_ReturnsNotFound()
    {
        var request = new CreateInterviewRequest(
            JobApplicationId: Guid.NewGuid(),
            InterviewType: InterviewType.HrScreening,
            ScheduledAt: DateTimeOffset.UtcNow,
            Location: "Phone call",
            Notes: "Initial screening");

        var response = await HttpClient.PostAsJsonAsync("/api/v1/interviews", request, ct);
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CreateInterview_WithInvalidData_ReturnsBadRequest()
    {
        var request = new CreateInterviewRequest(
            JobApplicationId: Guid.Empty,
            InterviewType: (InterviewType)999,
            ScheduledAt: default,
            Location: new string('a', 201),
            Notes: new string('b', 501));

        var response = await HttpClient.PostAsJsonAsync("/api/v1/interviews", request, ct);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
