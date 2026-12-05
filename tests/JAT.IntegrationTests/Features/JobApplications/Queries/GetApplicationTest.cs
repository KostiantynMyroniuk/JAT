using JAT.API.Domain.Entities;
using JAT.API.Domain.Enums;
using JAT.API.Features.JobApplications.Dtos;
using JAT.API.Infrastructure.Persistence;
using Microsoft.AspNetCore.Http.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace JAT.IntegrationTests.Features.JobApplications.Queries
{
    public class GetApplicationTest(
        CustomWebApplicationFactory factory) : IntegrationTestsBase(factory)
    {
        private JsonSerializerOptions JsonOptions = 
            factory.Services.GetRequiredService<IOptions<JsonOptions>>().Value.SerializerOptions;

        [Fact]
        public async Task GetApplication_WhenExists_ReturnsValidDto()
        {
            var application = new JobApplication
            {
                Title = "Test",
                Notes = "TestNotes",
                Status = JobApplicationStatus.Applied
            };

            application.SetTags([Tag.Create("Tag1"), Tag.Create("Tag2")]);
            application.AddResumeFile(
                "testFile.pdf",
                "storageName",
                "application/pdf",
                1234);

            await using (var scope = Factory.Services.CreateAsyncScope()) 
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.JobApplications.Add(application);
                await context.SaveChangesAsync();
            }

            var result = await HttpClient.GetAsync($"api/v1/applications/{application.Id}");
            Assert.Equal(HttpStatusCode.OK, result.StatusCode);

            var dto = await result.Content.ReadFromJsonAsync<JobApplicationDto>(JsonOptions);

            Assert.NotNull(dto);
            Assert.Equal(application.Title, dto.Title);
            Assert.Equal(application.Status, dto.Status);
            Assert.Equal(application.Notes, dto.Notes);

            Assert.Equal(["Tag1", "Tag2"], dto.Tags.Select(t => t.Name));

            Assert.NotNull(dto.ResumeFile);
            Assert.Equal(application.ResumeFile?.OriginalName, dto.ResumeFile?.OriginalName);
            Assert.Equal(application.ResumeFile?.Size, dto.ResumeFile?.Size);
        }

        [Fact]
        public async Task GetApplication_WithoutResume_ReturnsNullResume()
        {
            var application = new JobApplication { Title = "No CV Test", Status = JobApplicationStatus.Applied };

            await using (var scope = Factory.Services.CreateAsyncScope())
            {
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                context.JobApplications.Add(application);
                await context.SaveChangesAsync();
            }

            var response = await HttpClient.GetAsync($"api/v1/applications/{application.Id}");
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var dto = await response.Content.ReadFromJsonAsync<JobApplicationDto>(JsonOptions);
            Assert.Null(dto!.ResumeFile);
        }

        [Fact]
        public async Task GetApplication_WhenNotFound_Returns404()
        {
            var response = await HttpClient.GetAsync($"api/v1/applications/{Guid.NewGuid()}");
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }
    }
}
