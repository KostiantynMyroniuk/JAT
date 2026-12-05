using System.Net;
using System.Net.Http.Json;
using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Features.ResumeFiles.Dtos;
using JAT.API.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace JAT.IntegrationTests.Features.ResumeFiles;

public class GetResumeFileSasTests(
    CustomWebApplicationFactory factory) : IClassFixture<CustomWebApplicationFactory>
{
    private readonly HttpClient _httpClient = factory.CreateClient();

    [Fact]
    public async Task GetResumeFileSas_WhenResumeExists_ReturnsMetadataAndSasUrl()
    {
        var application = new JobApplication
        {
            Title = "Backend Engineer",
            Status = JobApplicationStatus.Applied
        };
        var storageName = ResumeFile.GetStorageName("resume.pdf");
        var resume = application.AddResumeFile("resume.pdf", storageName, "application/pdf", 128);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
            context.JobApplications.Add(application);
            await context.SaveChangesAsync();
        }

        var response = await _httpClient.GetAsync($"/api/v1/applications/{application.Id}/resume");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var dto = await response.Content.ReadFromJsonAsync<ResumeFileSasDto>();
        Assert.NotNull(dto);
        Assert.Equal(resume.Id, dto.Id);
        Assert.Equal("resume.pdf", dto.OriginalName);
        Assert.Equal("application/pdf", dto.ContentType);
        Assert.Equal(128, dto.Size);
        Assert.Contains(storageName, dto.DownloadUrl);
        Assert.Contains("sp=r", dto.DownloadUrl);
    }

    [Fact]
    public async Task GetResumeFileSas_WhenResumeDoesNotExist_ReturnsNotFound()
    {
        var response = await _httpClient.GetAsync($"/api/v1/applications/{Guid.NewGuid()}/resume");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
