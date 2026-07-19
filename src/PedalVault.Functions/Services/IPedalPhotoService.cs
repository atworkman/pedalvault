using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public interface IPedalPhotoService
{
    Task<PedalPhotoUploadResult> UploadPhotoAsync(
        Guid pedalId,
        PedalPhotoUploadRequest? request,
        CancellationToken cancellationToken);
}
