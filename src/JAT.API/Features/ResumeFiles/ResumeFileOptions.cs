using System.ComponentModel.DataAnnotations;

namespace JAT.API.Features.ResumeFiles;

public sealed class ResumeFileOptions
{
    public const string Section = "ResumeFile";

    [Range(1, 50 * 1024 * 1024)]
    public long MaxSizeBytes { get; init; } = 5 * 1024 * 1024;
}
