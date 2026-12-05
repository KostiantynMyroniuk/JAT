namespace JAT.API.Features.JobApplications.Dtos
{
    public sealed record JobApplicationResumeDto(
        Guid ResumeFileId,
        string OriginalName,
        long Size);
}
