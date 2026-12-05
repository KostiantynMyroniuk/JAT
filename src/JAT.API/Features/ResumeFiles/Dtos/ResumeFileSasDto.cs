namespace JAT.API.Features.ResumeFiles.Dtos;

public sealed record ResumeFileSasDto(
    Guid Id,
    string OriginalName,
    string ContentType,
    long Size,
    string DownloadUrl);
