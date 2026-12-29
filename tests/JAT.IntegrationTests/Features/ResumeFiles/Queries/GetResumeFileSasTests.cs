using System.Net;
using System.Net.Http.Json;
using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Features.ResumeFiles.Dtos;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.Extensions.DependencyInjection;

namespace JAT.IntegrationTests.Features.ResumeFiles.Queries;

public class GetResumeFileSasTests(
    CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
{
    private readonly CancellationToken ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task GetResumeFileSas_WhenResumeExists_ReturnsMetadataAndSasUrl()
    {
        var userId = TestAuthHandler.DefaultUserId;

        var application = new JobApplication
        {
            UserId = userId,
            Title = "Backend Engineer",
            Status = JobApplicationStatus.Applied
        };
        var storageName = ResumeFile.GetStorageName("resume.pdf");
        var resume = application.AddResumeFile(userId, "resume.pdf", storageName, "application/pdf", 128);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.JobApplications.Add(application);
            await context.SaveChangesAsync(ct);
        }

        var response = await HttpClient.GetAsync($"/api/v1/applications/{application.Id}/resume", ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ResumeFileSasDto>(ct);
        Assert.NotNull(dto);
        Assert.Equal(resume.Id, dto.Id);
        Assert.Equal("resume.pdf", dto.OriginalName);
        Assert.Equal("application/pdf", dto.ContentType);
        Assert.Equal(128, dto.Size);
        Assert.Contains(storageName, dto.DownloadUrl);
    }

    [Fact]
    public async Task GetResumeFileSas_WhenResumeDoesNotExist_ReturnsNotFound()
    {
        var response = await HttpClient.GetAsync($"/api/v1/applications/{Guid.NewGuid()}/resume", ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
