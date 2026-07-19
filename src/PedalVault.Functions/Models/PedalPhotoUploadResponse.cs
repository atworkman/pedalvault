namespace PedalVault.Functions.Models;

public class PedalPhotoUploadResponse
{
    public required Guid PedalId { get; set; }

    public required string BlobName { get; set; }

    public required string ContentType { get; set; }

    public required DateTime UploadedUtc { get; set; }
}
