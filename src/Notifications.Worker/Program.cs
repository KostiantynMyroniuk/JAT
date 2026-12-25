using Microsoft.EntityFrameworkCore;
using Notifications.Worker.Infrastructure.Email;
using Notifications.Worker.Infrastructure.Messaging;
using Notifications.Worker.Infrastructure.Persistence;

var builder = Host.CreateApplicationBuilder(args);

builder.Services
    .AddServiceBusConfigurations()
    .AddEmailConfigurations()
    .AddPersistence(builder.Configuration);

var host = builder.Build();

if (host.Services.GetRequiredService<IHostEnvironment>().IsDevelopment())
{
    await using (var scope = host.Services.CreateAsyncScope())
    {
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();
    }
}

host.Run();
