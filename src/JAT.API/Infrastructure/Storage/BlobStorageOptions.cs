using System.ComponentModel.DataAnnotations;

namespace JAT.API.Infrastructure.Storage;

public sealed class BlobStorageOptions
{
    public const string Section = "Azure:BlobStorage";

    public string? ConnectionString { get; init; }
    public string? Endpoint { get; init; }

    [Required]
    public string ContainerName { get; init; } = default!;

    [Range(1, 60)]
    public int SasExpiryMinutes { get; init; } = 10;

    public bool CreateContainerIfNotExists { get; init; } = false;
}
