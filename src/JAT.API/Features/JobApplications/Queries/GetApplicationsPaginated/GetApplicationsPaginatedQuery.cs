using FluentValidation;
using JAT.API.Common.Handlers;
using JAT.API.Common.Pagination;
using JAT.API.Common.Results;
using JAT.API.Domain.Enums;
using JAT.API.Features.JobApplications.Dtos;
using JAT.API.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace JAT.API.Features.JobApplications.Queries.GetApplicationsPaginated;

public sealed record GetApplicationsPaginatedQuery(
    JobApplicationStatus? Status,
    int PageNumber = 1,
    int PageSize = 10);

public sealed class GetApplicationsPaginatedValidator : AbstractValidator<GetApplicationsPaginatedQuery>
{
    public GetApplicationsPaginatedValidator()
    {
        RuleFor(r => r.PageNumber)
            .InclusiveBetween(1, 100_000);

        RuleFor(r => r.PageSize)
            .InclusiveBetween(1, 100);

        RuleFor(r => r.Status)
            .IsInEnum()
            .When(r => r.Status.HasValue);
    }
}

public sealed class GetApplicationsPaginatedHandler(
    ApplicationDbContext context,
    IValidator<GetApplicationsPaginatedQuery> validator)
    : IHandler<GetApplicationsPaginatedQuery, Result<PaginatedList<JobApplicationListDto>>>
{
    public async Task<Result<PaginatedList<JobApplicationListDto>>> HandleAsync(
        GetApplicationsPaginatedQuery query,
        CancellationToken ct = default)
    {
        var validationResult = await validator.ValidateAsync(query, ct);
        if (!validationResult.IsValid)
        {
            return Result.Failure<PaginatedList<JobApplicationListDto>>(validationResult.ToValidationError());
        }

        var dbQuery = context.JobApplications.AsNoTracking();

        if (query.Status.HasValue)
        {
            dbQuery = dbQuery.Where(a => a.Status == query.Status.Value);
        }

        var totalCount = await dbQuery.CountAsync(ct);

        var items = await dbQuery
            .OrderByDescending(i => i.CreatedAt)
            .ThenBy(i => i.Id)
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .Select(a => new JobApplicationListDto(
                a.Id,
                a.Title,
                a.Notes,
                a.Status,
                a.Url,
                a.AppliedAt,
                a.SalaryMin,
                a.SalaryMax,
                a.Tags
                    .OrderBy(t => t.Name)
                    .Select(t => new JobApplicationTagDto(t.Id, t.Name))
                    .ToList()))
            .ToListAsync(ct);

        return Result.Success(
            new PaginatedList<JobApplicationListDto>(items, query.PageNumber, query.PageSize, totalCount));
    }
}
