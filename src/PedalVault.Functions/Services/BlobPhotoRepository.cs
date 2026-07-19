using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;

namespace PedalVault.Functions.Services;

public class BlobPhotoRepository : IBlobPhotoRepository
{
    private readonly BlobContainerClient _containerClient;

    public BlobPhotoRepository(BlobContainerClient containerClient)
    {
        _containerClient = containerClient;
    }

    public async Task<string> UploadAsync(
        string blobName,
        Stream content,
        string contentType,
        IReadOnlyDictionary<string, string> metadata,
        CancellationToken cancellationToken)
    {
        var blobClient = _containerClient.GetBlobClient(blobName);

        var uploadOptions = new BlobUploadOptions
        {
            HttpHeaders = new BlobHttpHeaders { ContentType = contentType },
            Metadata = new Dictionary<string, string>(metadata)
        };

        await blobClient.UploadAsync(content, uploadOptions, cancellationToken);

        return blobName;
    }
}
