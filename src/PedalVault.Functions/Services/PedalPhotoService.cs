using System.Globalization;
using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public class PedalPhotoService : IPedalPhotoService
{
    private const long MaxFileSizeBytes = 10 * 1024 * 1024;

    // Extension is derived from the validated content type rather than the caller-supplied file
    // name, so blob names never carry unsafe or unexpected extensions.
    private static readonly IReadOnlyDictionary<string, string> AllowedContentTypeExtensions =
        new Dictionary<string, string>
        {
            ["image/jpeg"] = ".jpg",
            ["image/png"] = ".png",
            ["image/webp"] = ".webp"
        };

    private readonly IPedalRepository _pedalRepository;
    private readonly IBlobPhotoRepository _blobPhotoRepository;

    public PedalPhotoService(IPedalRepository pedalRepository, IBlobPhotoRepository blobPhotoRepository)
    {
        _pedalRepository = pedalRepository;
        _blobPhotoRepository = blobPhotoRepository;
    }

    public async Task<PedalPhotoUploadResult> UploadPhotoAsync(
        Guid pedalId,
        PedalPhotoUploadRequest? request,
        CancellationToken cancellationToken)
    {
        var validationErrors = Validate(request, out var extension);
        if (validationErrors.Count > 0)
        {
            return PedalPhotoUploadResult.ValidationFailed(validationErrors);
        }

        var pedal = await _pedalRepository.GetByIdAsync(pedalId, cancellationToken);
        if (pedal is null)
        {
            return PedalPhotoUploadResult.PedalNotFound();
        }

        var blobName = $"{pedalId}/{Guid.NewGuid()}{extension}";
        var uploadedUtc = DateTime.UtcNow;

        var metadata = new Dictionary<string, string>
        {
            ["pedalId"] = pedalId.ToString(),
            ["uploadedUtc"] = uploadedUtc.ToString("O", CultureInfo.InvariantCulture),
            ["originalFileName"] = request!.FileName ?? string.Empty
        };

        var storedBlobName = await _blobPhotoRepository.UploadAsync(
            blobName,
            request.Content,
            request.ContentType!,
            metadata,
            cancellationToken);

        return PedalPhotoUploadResult.Success(new PedalPhotoUploadResponse
        {
            PedalId = pedalId,
            BlobName = storedBlobName,
            ContentType = request.ContentType!,
            UploadedUtc = uploadedUtc
        });
    }

    private static IReadOnlyList<string> Validate(PedalPhotoUploadRequest? request, out string extension)
    {
        extension = string.Empty;
        var errors = new List<string>();

        if (request is null)
        {
            errors.Add("A file is required.");
            return errors;
        }

        if (request.Length == 0)
        {
            errors.Add("File cannot be empty.");
        }

        var contentType = request.ContentType;
        if (contentType is null || !AllowedContentTypeExtensions.TryGetValue(contentType, out var matchedExtension))
        {
            errors.Add("Unsupported content type. Allowed types: image/jpeg, image/png, image/webp.");
        }
        else
        {
            extension = matchedExtension;
        }

        if (request.Length > MaxFileSizeBytes)
        {
            errors.Add("File exceeds the maximum allowed size of 10 MB.");
        }

        return errors;
    }
}
