using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

public class FakeBlobPhotoRepository : IBlobPhotoRepository
{
    public bool WasCalled { get; private set; }

    public string? LastBlobName { get; private set; }

    public string? LastContentType { get; private set; }

    public IReadOnlyDictionary<string, string>? LastMetadata { get; private set; }

    public CancellationToken? LastCancellationToken { get; private set; }

    public Task<string> UploadAsync(
        string blobName,
        Stream content,
        string contentType,
        IReadOnlyDictionary<string, string> metadata,
        CancellationToken cancellationToken)
    {
        WasCalled = true;
        LastBlobName = blobName;
        LastContentType = contentType;
        LastMetadata = metadata;
        LastCancellationToken = cancellationToken;

        return Task.FromResult(blobName);
    }
}
