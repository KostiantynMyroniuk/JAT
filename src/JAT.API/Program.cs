using System.Security.Claims;
using System.Text.Json.Serialization;
using FluentValidation;
using JAT.API.Common.Endpoints;
using JAT.API.Common.Handlers;
using JAT.API.ExceptionHandling;
using JAT.API.Extensions;
using JAT.API.Features.Auth;
using JAT.API.Features.ResumeFiles;
using JAT.API.Infrastructure.Auth;
using JAT.API.Infrastructure.Messaging;
using JAT.API.Infrastructure.Messaging.Outbox;
using JAT.API.Infrastructure.Messaging.ServiceBus;
using JAT.API.Infrastructure.Persistence;
using JAT.API.Infrastructure.Storage;
using JAT.API.Mcp;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddSingleton(TimeProvider.System);

builder.Services.ConfigureHttpJsonOptions(o =>
    o.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddTelemetry();

builder.Services
    .AddExceptionHandler<GlobalExceptionHandler>()
    .AddProblemDetails()
    .AddAuth(builder.Configuration)
    .AddPersistence(builder.Configuration)
    .AddBlobStorage()
    .AddResumeFileConfigs()
    .AddMessaging(b => {
        b.AddOutbox<ApplicationDbContext>();
        b.UseServiceBus();
    })
    .AddCustomHealthChecks()
    .AddVersioning()
    .AddEndpoints(typeof(Program).Assembly)
    .AddHandlers(typeof(Program).Assembly)
    .AddValidatorsFromAssemblyContaining<Program>()
    .AddMcpServices();

var app = builder.Build();

app.UseExceptionHandler();

if (app.Configuration.GetValue<bool>("Database:MigrateOnStart"))
{
    using var scope = app.Services.CreateScope();
    var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await context.Database.MigrateAsync();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapCustomHealthChecks();

app.UseOpenApiDocumentation();

app.MapVersionedApi();

app.MapAuthApi();

app.MapMcpServer();

app.Run();
