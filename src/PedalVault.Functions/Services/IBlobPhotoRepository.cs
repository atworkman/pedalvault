namespace PedalVault.Functions.Services;

public interface IBlobPhotoRepository
{
    Task<string> UploadAsync(
        string blobName,
        Stream content,
        string contentType,
        IReadOnlyDictionary<string, string> metadata,
        CancellationToken cancellationToken);
}
