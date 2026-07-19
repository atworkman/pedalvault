namespace PedalVault.Functions.Models;

public class PedalPhotoUploadRequest
{
    public required Stream Content { get; set; }

    public string? ContentType { get; set; }

    public string? FileName { get; set; }

    public required long Length { get; set; }
}
