using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Features.JobApplications.Commands.UpdateApplication;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;

namespace JAT.IntegrationTests.Features.JobApplications.Commands
{
    public class UpdateApplicationTests(
        CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
    {
        private readonly CancellationToken ct = TestContext.Current.CancellationToken;

        [Fact]
        public async Task UpdateApplication_WithValidData_ReturnsNoContent()
        {
            var application = new JobApplication()
            {
                UserId = TestAuthHandler.DefaultUserId,
                Title = "ExampleTitle",
                Notes = "ExampleNotes",
                Status = JobApplicationStatus.Applied,
                Url = "https://example.com/job",
                AppliedAt = DateTimeOffset.UtcNow,
                SalaryMin = 5000,
                SalaryMax = 7000
            };

            await using (var arrangeScope = Factory.Services.CreateAsyncScope())
            {
                var context = arrangeScope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.JobApplications.Add(application);
                await context.SaveChangesAsync(ct);
            }

            var request = new UpdateApplicationRequest(
                Title: "ExampleTitleUpdated",
                Notes: "ExampleNotesUpdated",
                Status: JobApplicationStatus.Ghosted,
                Url: "https://example.com/job",
                AppliedAt: DateTimeOffset.UtcNow,
                SalaryMin: 400,
                SalaryMax: 900);

            var result = await HttpClient.PutAsJsonAsync($"/api/v1/applications/{application.Id}", request, ct);
            Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);

            using var scope = factory.Services.CreateScope();
            var assertContext = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

            var updatedApplication = await assertContext.JobApplications
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstAsync(a => a.Id == application.Id, ct);

            Assert.Equal(request.Title, updatedApplication.Title);
            Assert.Equal(request.Notes, updatedApplication.Notes);
            Assert.Equal(request.Status, updatedApplication.Status);
        }
    }
}
