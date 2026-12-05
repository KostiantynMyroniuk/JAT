using Azure.Identity;
using Azure.Storage.Blobs;
using JAT.API.Common.Abstractions;
using Microsoft.Extensions.Options;

namespace JAT.API.Infrastructure.Storage;

public static class StorageExtensions
{
    public static IServiceCollection AddBlobStorage(this IServiceCollection services)
    {
        services.AddOptions<BlobStorageOptions>()
            .BindConfiguration(BlobStorageOptions.Section)
            .ValidateDataAnnotations()
            .Validate(
                o => !string.IsNullOrWhiteSpace(o.ConnectionString)
                    || Uri.TryCreate(o.Endpoint, UriKind.Absolute, out _),
                "Either Azure:BlobStorage:ConnectionString or a valid Azure:BlobStorage:Endpoint must be configured.")
            .ValidateOnStart();

        services.AddSingleton(sp =>
        {
            var opt = sp.GetRequiredService<IOptions<BlobStorageOptions>>().Value;

            if (!string.IsNullOrWhiteSpace(opt.ConnectionString))
            {
                return new BlobServiceClient(opt.ConnectionString);
            }

            return new BlobServiceClient(
                new Uri(opt.Endpoint!),
                new DefaultAzureCredential());
        });

        services.AddSingleton<IFileStorage, AzureBlobFileStorage>();

        return services;
    }
}
