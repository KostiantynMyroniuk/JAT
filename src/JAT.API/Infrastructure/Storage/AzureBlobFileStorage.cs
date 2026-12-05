using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using Azure.Storage.Sas;
using JAT.API.Common.Abstractions;
using Microsoft.Extensions.Options;

namespace JAT.API.Infrastructure.Storage;

public sealed class AzureBlobFileStorage(
    BlobServiceClient serviceClient,
    IOptions<BlobStorageOptions> options,
    TimeProvider timeProvider,
    ILogger<AzureBlobFileStorage> logger) : IFileStorage
{
    private readonly BlobStorageOptions _options = options.Value;
    private readonly BlobContainerClient _blobContainerClient =
        serviceClient.GetBlobContainerClient(options.Value.ContainerName);
    private readonly SemaphoreSlim _containerInitLock = new(1, 1);
    private volatile bool _containerEnsured;

    public async Task UploadFileAsync(
        string storageFileName,
        Stream content,
        string contentType,
        CancellationToken ct = default)
    {
        await EnsureContainerExistsAsync(ct);

        var blobClient = _blobContainerClient.GetBlobClient(storageFileName);

        await blobClient.UploadAsync(
            content,
            new BlobUploadOptions
            {
                HttpHeaders = new BlobHttpHeaders { ContentType = contentType }
            },
            ct);
    }

    public async Task DeleteFileAsync(string storageFileName, CancellationToken ct = default)
    {
        var blobClient = _blobContainerClient.GetBlobClient(storageFileName);
        await blobClient.DeleteIfExistsAsync(DeleteSnapshotsOption.IncludeSnapshots, cancellationToken: ct);
    }

    public async Task<string> GetReadSasUrlAsync(
        string storageFileName,
        string? downloadFileName = null,
        CancellationToken ct = default)
    {
        var blobClient = _blobContainerClient.GetBlobClient(storageFileName);

        var now = timeProvider.GetUtcNow();
        var expiresOn = now.AddMinutes(_options.SasExpiryMinutes);

        var sas = new BlobSasBuilder
        {
            BlobContainerName = blobClient.BlobContainerName,
            BlobName = blobClient.Name,
            Resource = "b",
            StartsOn = now.AddMinutes(-1),
            ExpiresOn = expiresOn,
            Protocol = string.Equals(blobClient.Uri.Scheme, Uri.UriSchemeHttps, StringComparison.OrdinalIgnoreCase)
                ? SasProtocol.Https
                : SasProtocol.HttpsAndHttp
        };

        if (!string.IsNullOrWhiteSpace(downloadFileName))
        {
            var safeFileName = SanitizeContentDispositionFileName(downloadFileName);
            sas.ContentDisposition = $"inline; filename=\"{safeFileName}\"";
        }

        sas.SetPermissions(BlobSasPermissions.Read);

        if (blobClient.CanGenerateSasUri)
        {
            return blobClient.GenerateSasUri(sas).ToString();
        }

        var delegationKey = await serviceClient.GetUserDelegationKeyAsync(
            now.AddMinutes(-5),
            expiresOn.AddMinutes(5),
            ct);

        var uriBuilder = new BlobUriBuilder(blobClient.Uri)
        {
            Sas = sas.ToSasQueryParameters(delegationKey.Value, serviceClient.AccountName)
        };

        return uriBuilder.ToUri().ToString();
    }

    private async Task EnsureContainerExistsAsync(CancellationToken ct)
    {
        if (!_options.CreateContainerIfNotExists || _containerEnsured)
        {
            return;
        }

        await _containerInitLock.WaitAsync(ct);
        try
        {
            if (_containerEnsured)
            {
                return;
            }

            await _blobContainerClient.CreateIfNotExistsAsync(PublicAccessType.None, cancellationToken: ct);
            _containerEnsured = true;
            logger.LogInformation("Ensured blob container {ContainerName} exists.", _options.ContainerName);
        }
        finally
        {
            _containerInitLock.Release();
        }
    }

    private static string SanitizeContentDispositionFileName(string fileName)
    {
        var name = Path.GetFileName(fileName);
        return name
            .Replace("\"", string.Empty, StringComparison.Ordinal)
            .Replace("\r", string.Empty, StringComparison.Ordinal)
            .Replace("\n", string.Empty, StringComparison.Ordinal);
    }
}
