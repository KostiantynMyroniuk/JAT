using JAT.API.Domain.Enums;

namespace JAT.API.Features.JobApplications.Dtos
{
    public record JobApplicationListDto(
        Guid Id,
        string Title,
        string? Notes,
        JobApplicationStatus Status,
        string? Url,
        DateTimeOffset? AppliedAt,
        decimal? SalaryMin,
        decimal? SalaryMax,
        IReadOnlyList<JobApplicationTagDto> Tags);
}
