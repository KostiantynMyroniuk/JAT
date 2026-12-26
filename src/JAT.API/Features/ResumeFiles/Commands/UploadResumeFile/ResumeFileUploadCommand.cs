using FluentValidation;
using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Domain.Entities;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace JAT.API.Features.ResumeFiles.Commands.UploadResumeFile;

public sealed record ResumeFileUploadCommand(
    Guid ApplicationId,
    Stream Content,
    string OriginalName,
    string ContentType,
    long Size);

public sealed class ResumeFileUploadCommandValidator : AbstractValidator<ResumeFileUploadCommand>
{
    public ResumeFileUploadCommandValidator(IOptions<ResumeFileOptions> options)
    {
        RuleFor(r => r.ApplicationId)
            .NotEmpty();

        RuleFor(r => r.Content)
            .NotNull();

        RuleFor(r => r.OriginalName)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(255)
            .Must(n => ResumeFilePolicy.TryGetExtension(n, out _))
            .WithMessage("Given file type is not allowed.");

        RuleFor(r => r.ContentType)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .MaximumLength(100)
            .Must((request, contentType) =>
                ResumeFilePolicy.TryGetExtension(request.OriginalName, out var ext)
                && ResumeFilePolicy.IsContentTypeAllowed(ext, contentType))
            .WithMessage("Content type does not match the file extension.");

        RuleFor(r => r.Size)
            .GreaterThan(0)
            .LessThanOrEqualTo(options.Value.MaxSizeBytes);
    }
}

public sealed class ResumeFileUploadCommandHandler(
    ApplicationDbContext context,
    IValidator<ResumeFileUploadCommand> validator,
    IFileStorage fileStorage,
    ICurrentUserService userService,
    ILogger<ResumeFileUploadCommandHandler> logger) : IHandler<ResumeFileUploadCommand, Result<Guid>>
{
    public async Task<Result<Guid>> HandleAsync(
        ResumeFileUploadCommand request,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(request, ct);
        if (!validationResult.IsValid)
        {
            return Result.Failure<Guid>(validationResult.ToValidationError());
        }

        ResumeFilePolicy.TryGetExtension(request.OriginalName, out var ext);
        if (!await ResumeFilePolicy.HasValidSignatureAsync(ext, request.Content, ct))
        {
            return Result.Failure<Guid>(
                Error.Validation("File content does not match the declared file type.", nameof(request.Content)));
        }

        var application = await context.JobApplications
            .Include(a => a.ResumeFile)
            .FirstOrDefaultAsync(a => a.Id == request.ApplicationId, ct);

        if (application is null)
        {
            return Result.Failure<Guid>(
                Error.NotFound($"Application: {request.ApplicationId} not found"));
        }

        if (application.ResumeFile != null)
        {
            return Result.Failure<Guid>(
                Error.Conflict("Resume file already exists"));
        }

        var storageFileName = ResumeFile.GetStorageName(request.OriginalName);
        var normalizedContentType = request.ContentType.Trim().ToLowerInvariant();

        await fileStorage.UploadFileAsync(storageFileName, request.Content, normalizedContentType, ct);

        var resumeFile = application.AddResumeFile(
            userService.UserId,
            request.OriginalName,
            storageFileName,
            normalizedContentType,
            request.Size);

        try
        {
            await context.SaveChangesAsync(ct);
        }
        catch
        {
            await TryDeleteBlobAsync(storageFileName, "compensating failed upload", CancellationToken.None);
            throw;
        }

        return Result.Success(resumeFile.Id);
    }

    private async Task TryDeleteBlobAsync(string storageFileName, string reason, CancellationToken ct)
    {
        try
        {
            await fileStorage.DeleteFileAsync(storageFileName, ct);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to delete blob {StorageName} while {Reason}.", storageFileName, reason);
        }
    }
}
