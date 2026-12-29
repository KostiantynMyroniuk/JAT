using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace JAT.IntegrationTests.Features.JobApplications.Commands
{
    public class DeleteApplicationTests(
        CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
    {
        private readonly CancellationToken ct = TestContext.Current.CancellationToken;

        [Fact]
        public async Task DeleteApplication_WithValidData_ReturnsNoContent()
        {
            using var scope = factory.Services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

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

            context.JobApplications.Add(application);
            await context.SaveChangesAsync(ct);

            var result = await HttpClient.DeleteAsync($"/api/v1/applications/{application.Id}", ct);
            Assert.Equal(HttpStatusCode.NoContent, result.StatusCode);

            var deletedApplication = await context.JobApplications
                .IgnoreQueryFilters()
                .AsNoTracking()
                .FirstOrDefaultAsync(a => a.Id == application.Id, ct);

            Assert.Null(deletedApplication);
        }
    }
}
