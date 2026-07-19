using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

public class FakePedalPhotoService : IPedalPhotoService
{
    public bool WasCalled { get; private set; }

    public Task<PedalPhotoUploadResult> UploadPhotoAsync(
        Guid pedalId,
        PedalPhotoUploadRequest? request,
        CancellationToken cancellationToken)
    {
        WasCalled = true;
        return Task.FromResult(PedalPhotoUploadResult.PedalNotFound());
    }
}
