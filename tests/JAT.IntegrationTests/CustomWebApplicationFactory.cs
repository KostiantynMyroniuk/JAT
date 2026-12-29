using JAT.API.Common.Abstractions;
using JAT.API.Domain.Entities;
using JAT.API.Infrastructure.Persistence;
using JAT.IntegrationTests.Auth;
using JAT.IntegrationTests.Fakes;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Testcontainers.MsSql;
using static Microsoft.ApplicationInsights.MetricDimensionNames.TelemetryContext;

namespace JAT.IntegrationTests;

public class CustomWebApplicationFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private readonly MsSqlContainer _dbContainer = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2022-latest")
        .WithPassword("Strong_P@ssword!")
        .Build();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseSetting("ConnectionStrings:JatDb", _dbContainer.GetConnectionString());
        builder.UseSetting("Azure:BlobStorage:ConnectionString", "UseDevelopmentStorage=true");
        builder.UseSetting("Azure:BlobStorage:ContainerName", "resumes");
        builder.UseSetting("Azure:ServiceBus:ConnectionString", "Endpoint=sb://localhost/;SharedAccessKeyName=test;SharedAccessKey=dGVzdA==");
        builder.UseSetting("AzureMonitor:ConnectionString", "InstrumentationKey=00000000-0000-0000-0000-000000000000");

        builder.UseSetting("AzureAd:Instance", "https://login.microsoftonline.com/");
        builder.UseSetting("AzureAd:TenantId", "00000000-0000-0000-0000-000000000000");
        builder.UseSetting("AzureAd:ClientId", "00000000-0000-0000-0000-000000000001");
        builder.UseSetting("AzureAd:Audience", "api://00000000-0000-0000-0000-000000000001");

        builder.ConfigureTestServices(services =>
        {
            services.AddAuthentication(o =>
            {
                o.DefaultScheme = TestAuthHandler.Scheme;
                o.DefaultAuthenticateScheme = TestAuthHandler.Scheme;
                o.DefaultChallengeScheme = TestAuthHandler.Scheme;
            })
            .AddScheme<AuthenticationSchemeOptions, TestAuthHandler>(TestAuthHandler.Scheme, _ => { });

            services.RemoveAll<IEventPublisher>();
            services.AddSingleton<FakeEventPublisher>();
            services.AddSingleton<IEventPublisher>(sp => sp.GetRequiredService<FakeEventPublisher>());

            services.RemoveAll<IFileStorage>();
            services.AddSingleton<FakeFileStorage>();
            services.AddSingleton<IFileStorage>(sp => sp.GetRequiredService<FakeFileStorage>());
        });
    }

    public async ValueTask InitializeAsync()
    {
        await _dbContainer.StartAsync();

        using var scope = Services.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
    }

    public async ValueTask ResetAsync()
    {
        using var scope = Services.CreateAsyncScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();

        await context.JobApplications.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Contacts.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.ResumeFiles.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Interviews.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.Tags.IgnoreQueryFilters().ExecuteDeleteAsync();
        await context.UserProfiles.IgnoreQueryFilters().ExecuteDeleteAsync();

        Services.GetRequiredService<FakeEventPublisher>().Clear();
        Services.GetRequiredService<FakeFileStorage>().Clear();
    }

    public override async ValueTask DisposeAsync()
    {
        await _dbContainer.DisposeAsync();
        await base.DisposeAsync();
    }
}
