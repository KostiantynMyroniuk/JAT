using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JAT.IntegrationTests.Features.ResumeFiles.Commands;

public class UploadResumeFileTests(
    CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
{
    private readonly CancellationToken ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task UploadResumeFile_WithValidPdf_PersistsEntityAndUploadsBlob()
    {
        var application = await CreateApplicationAsync();
        var pdfBytes = Encoding.ASCII.GetBytes("%PDF-1.7\nSample Resume");

        using var content = CreateMultipartFile("my-resume.pdf", "application/pdf", pdfBytes);

        var response = await HttpClient.PostAsync(
            $"/api/v1/applications/{application.Id}/resume",
            content,
            ct);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var resumeFileId = await response.Content.ReadFromJsonAsync<Guid>(ct);
        Assert.NotEqual(Guid.Empty, resumeFileId);

        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var savedFile = await context.ResumeFiles
            .IgnoreQueryFilters()
            .AsNoTracking()
            .SingleAsync(f => f.JobApplicationId == application.Id, ct);

        Assert.Equal(resumeFileId, savedFile.Id);
        Assert.Equal("my-resume.pdf", savedFile.OriginalName);
        Assert.Equal("application/pdf", savedFile.ContentType);
        Assert.Equal(pdfBytes.Length, savedFile.Size);
        Assert.EndsWith(".pdf", savedFile.StorageName);
    }

    [Fact]
    public async Task UploadResumeFile_WhenApplicationNotFound_ReturnsNotFound()
    {
        var pdfBytes = Encoding.ASCII.GetBytes("%PDF-1.7\nSample");
        using var content = CreateMultipartFile("resume.pdf", "application/pdf", pdfBytes);

        var response = await HttpClient.PostAsync(
            $"/api/v1/applications/{Guid.NewGuid()}/resume",
            content,
            ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UploadResumeFile_WithSpoofedMagicBytes_ReturnsBadRequest()
    {
        var application = await CreateApplicationAsync();
        var fakeBytes = Encoding.ASCII.GetBytes("MZ-not-a-pdf");
        using var content = CreateMultipartFile("resume.pdf", "application/pdf", fakeBytes);

        var response = await HttpClient.PostAsync(
            $"/api/v1/applications/{application.Id}/resume",
            content,
            ct);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<JobApplication> CreateApplicationAsync()
    {
        var application = new JobApplication
        {
            UserId = TestAuthHandler.DefaultUserId,
            Title = "Senior .NET Developer",
            Status = JobApplicationStatus.Applied
        };

        await using var scope = factory.Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        context.JobApplications.Add(application);
        await context.SaveChangesAsync();
        return application;
    }

    private static MultipartFormDataContent CreateMultipartFile(
        string fileName,
        string contentType,
        byte[] bytes)
    {
        var multipart = new MultipartFormDataContent();
        var fileContent = new ByteArrayContent(bytes);
        fileContent.Headers.ContentType = new MediaTypeHeaderValue(contentType);
        multipart.Add(fileContent, "file", fileName);
        return multipart;
    }
}
