using FluentValidation;
using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.ResumeFiles.Commands.DeleteResumeFile;

public sealed record DeleteResumeFileCommand(Guid ApplicationId);

public sealed class DeleteResumeFileCommandValidator : AbstractValidator<DeleteResumeFileCommand>
{
    public DeleteResumeFileCommandValidator()
    {
        RuleFor(c => c.ApplicationId)
            .NotEmpty();
    }
}

public sealed class DeleteResumeFileCommandHandler(
    ApplicationDbContext context,
    IValidator<DeleteResumeFileCommand> validator,
    IFileStorage fileStorage,
    ILogger<DeleteResumeFileCommandHandler> logger) : IHandler<DeleteResumeFileCommand, Result>
{
    public async Task<Result> HandleAsync(
        DeleteResumeFileCommand command,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(command, ct);
        if (!validationResult.IsValid)
        {
            return Result.Failure(validationResult.ToValidationError());
        }

        var resumeFile = await context.ResumeFiles
            .FirstOrDefaultAsync(f => f.JobApplicationId == command.ApplicationId, ct);

        if (resumeFile is null)
        {
            return Result.Failure(
                Error.NotFound($"Resume file for application: {command.ApplicationId} not found"));
        }

        var storageName = resumeFile.StorageName;

        context.ResumeFiles.Remove(resumeFile);
        await context.SaveChangesAsync(ct);

        try
        {
            await fileStorage.DeleteFileAsync(storageName, CancellationToken.None);
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Failed to delete blob {StorageName} after removing ResumeFile {ResumeFileId}.",
                storageName,
                resumeFile.Id);
        }

        return Result.Success();
    }
}
