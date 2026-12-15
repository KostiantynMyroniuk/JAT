using System.Net;
using System.Text;
using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JAT.IntegrationTests.Features.ResumeFiles.Commands;

public class DeleteResumeFileTests(
    CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
{
    private readonly CancellationToken ct = TestContext.Current.CancellationToken;

    [Fact]
    public async Task DeleteResumeFile_WhenResumeDoesNotExist_ReturnsNotFound()
    {
        var response = await HttpClient.DeleteAsync($"/api/v1/applications/{Guid.NewGuid()}/resume", ct);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
}
