using FluentValidation;
using JAT.API.Common.Abstractions;
using JAT.API.Common.Handlers;
using JAT.API.Common.Results;
using JAT.API.Features.ResumeFiles.Dtos;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.ResumeFiles.Queries.GetResumeFileSas;

public sealed record GetResumeFileSasQuery(Guid ApplicationId);

public sealed class GetResumeFileSasQueryValidator : AbstractValidator<GetResumeFileSasQuery>
{
    public GetResumeFileSasQueryValidator()
    {
        RuleFor(q => q.ApplicationId)
            .NotEmpty();
    }
}

public sealed class GetResumeFileSasHandler(
    ApplicationDbContext context,
    IValidator<GetResumeFileSasQuery> validator,
    IFileStorage fileStorage) : IHandler<GetResumeFileSasQuery, Result<ResumeFileSasDto>>
{
    public async Task<Result<ResumeFileSasDto>> HandleAsync(
        GetResumeFileSasQuery query,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            return Result.Failure<ResumeFileSasDto>(validationResult.ToValidationError());
        }

        var resume = await context.ResumeFiles
            .AsNoTracking()
            .Where(f => f.JobApplicationId == query.ApplicationId)
            .Select(f => new
            {
                f.Id,
                f.OriginalName,
                f.StorageName,
                f.ContentType,
                f.Size
            })
            .FirstOrDefaultAsync(ct);

        if (resume is null)
        {
            return Result.Failure<ResumeFileSasDto>(
                Error.NotFound($"Resume file for application: {query.ApplicationId} not found"));
        }

        var sasUrl = await fileStorage.GetReadSasUrlAsync(resume.StorageName, resume.OriginalName, ct);

        return Result.Success(new ResumeFileSasDto(
            resume.Id,
            resume.OriginalName,
            resume.ContentType,
            resume.Size,
            sasUrl));
    }
}
