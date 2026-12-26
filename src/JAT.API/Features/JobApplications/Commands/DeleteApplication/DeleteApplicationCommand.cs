using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.JobApplications.Commands.DeleteApplication;

public sealed record DeleteApplicationCommand(Guid ApplicationId);

public sealed class DeleteApplicationHandler(
    ApplicationDbContext context,
    IFileStorage fileStorage,
    ILogger<DeleteApplicationHandler> logger)
    : IHandler<DeleteApplicationCommand, Result>
{
    public async Task<Result> HandleAsync(
        DeleteApplicationCommand command,
        CancellationToken ct = default)
    {
        var storageName = await context.ResumeFiles
            .AsNoTracking()
            .Where(f => f.JobApplicationId == command.ApplicationId)
            .Select(f => f.StorageName)
            .FirstOrDefaultAsync(ct);

        var rowsAffected = await context.JobApplications
            .Where(a => a.Id == command.ApplicationId)
            .ExecuteDeleteAsync(ct);

        if (rowsAffected == 0)
        {
            return Result.Failure(
                Error.NotFound($"Application: {command.ApplicationId} not found"));
        }

        if (!string.IsNullOrWhiteSpace(storageName))
        {
            try
            {
                await fileStorage.DeleteFileAsync(storageName, CancellationToken.None);
            }
            catch (Exception ex)
            {
                logger.LogWarning(
                    ex,
                    "Failed to delete blob {StorageName} after deleting Application {ApplicationId}.",
                    storageName,
                    command.ApplicationId);
            }
        }

        return Result.Success();
    }
}
