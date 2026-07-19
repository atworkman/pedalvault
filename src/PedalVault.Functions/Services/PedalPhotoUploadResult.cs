using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public enum PedalPhotoUploadStatus
{
    Success,
    ValidationFailed,
    PedalNotFound
}

public class PedalPhotoUploadResult
{
    private PedalPhotoUploadResult(
        PedalPhotoUploadResponse? photo,
        PedalPhotoUploadStatus status,
        IReadOnlyList<string> validationErrors)
    {
        Photo = photo;
        Status = status;
        ValidationErrors = validationErrors;
    }

    public PedalPhotoUploadResponse? Photo { get; }

    public PedalPhotoUploadStatus Status { get; }

    public IReadOnlyList<string> ValidationErrors { get; }

    public static PedalPhotoUploadResult Success(PedalPhotoUploadResponse photo) =>
        new(photo, PedalPhotoUploadStatus.Success, Array.Empty<string>());

    public static PedalPhotoUploadResult ValidationFailed(IReadOnlyList<string> validationErrors) =>
        new(null, PedalPhotoUploadStatus.ValidationFailed, validationErrors);

    public static PedalPhotoUploadResult PedalNotFound() =>
        new(null, PedalPhotoUploadStatus.PedalNotFound, Array.Empty<string>());
}
