using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Functions;

public class UploadPedalPhotoFunction
{
    private readonly IPedalPhotoService _pedalPhotoService;
    private readonly ILogger<UploadPedalPhotoFunction> _logger;

    public UploadPedalPhotoFunction(IPedalPhotoService pedalPhotoService, ILogger<UploadPedalPhotoFunction> logger)
    {
        _pedalPhotoService = pedalPhotoService;
        _logger = logger;
    }

    [Function("UploadPedalPhoto")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "pedals/{id}/photos")] HttpRequest req,
        string id)
    {
        if (!Guid.TryParse(id, out var pedalId))
        {
            _logger.LogWarning("Received invalid pedal id {PedalId} for photo upload", id);

            return new BadRequestObjectResult(new ValidationErrorResponse
            {
                Error = "Validation failed.",
                Details = new[] { "Id must be a valid GUID." }
            });
        }

        if (!req.HasFormContentType)
        {
            _logger.LogWarning("Received non-multipart request for photo upload for pedal {PedalId}", pedalId);

            return new BadRequestObjectResult(new ValidationErrorResponse
            {
                Error = "Validation failed.",
                Details = new[] { "Request must be multipart/form-data." }
            });
        }

        var form = await req.ReadFormAsync(req.HttpContext.RequestAborted);
        var formFile = form.Files.GetFile("file");

        PedalPhotoUploadRequest? uploadRequest = formFile is null
            ? null
            : new PedalPhotoUploadRequest
            {
                Content = formFile.OpenReadStream(),
                ContentType = formFile.ContentType,
                FileName = formFile.FileName,
                Length = formFile.Length
            };

        PedalPhotoUploadResult result;

        try
        {
            result = await _pedalPhotoService.UploadPhotoAsync(pedalId, uploadRequest, req.HttpContext.RequestAborted);
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Storage operation failed while uploading photo for pedal {PedalId}", pedalId);

            return new ObjectResult(new ErrorResponse { Error = "An unexpected error occurred while uploading the photo." })
            { StatusCode = StatusCodes.Status500InternalServerError };
        }

        switch (result.Status)
        {
            case PedalPhotoUploadStatus.ValidationFailed:
                _logger.LogWarning("Photo upload failed validation for pedal {PedalId}", pedalId);

                return new BadRequestObjectResult(new ValidationErrorResponse
                {
                    Error = "Validation failed.",
                    Details = result.ValidationErrors
                });

            case PedalPhotoUploadStatus.PedalNotFound:
                _logger.LogWarning("Pedal {PedalId} not found for photo upload", pedalId);

                return new NotFoundObjectResult(new ErrorResponse { Error = "Pedal not found." });

            default:
                _logger.LogInformation(
                    "Uploaded photo {BlobName} for pedal {PedalId}",
                    result.Photo!.BlobName,
                    pedalId);

                return new ObjectResult(result.Photo) { StatusCode = StatusCodes.Status201Created };
        }
    }
}
