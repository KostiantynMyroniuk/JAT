namespace JAT.API.Common.Abstractions;

public interface IFileStorage
{
    Task UploadFileAsync(
        string storageFileName,
        Stream content,
        string contentType,
        CancellationToken ct = default);

    Task<string> GetReadSasUrlAsync(
        string storageFileName,
        string? downloadFileName = null,
        CancellationToken ct = default);

    Task DeleteFileAsync(
        string storageFileName,
        CancellationToken ct = default);
}
