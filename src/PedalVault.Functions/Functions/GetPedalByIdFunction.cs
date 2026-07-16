using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Functions;

public class GetPedalByIdFunction
{
    private readonly IPedalService _pedalService;
    private readonly ILogger<GetPedalByIdFunction> _logger;

    public GetPedalByIdFunction(IPedalService pedalService, ILogger<GetPedalByIdFunction> logger)
    {
        _pedalService = pedalService;
        _logger = logger;
    }

    [Function("GetPedalById")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "pedals/{id}")] HttpRequest req,
        string id)
    {
        if (!Guid.TryParse(id, out var pedalId))
        {
            _logger.LogWarning("Received invalid pedal id {PedalId} for pedal lookup", id);

            return new BadRequestObjectResult(new ValidationErrorResponse
            {
                Error = "Validation failed.",
                Details = new[] { "Id must be a valid GUID." }
            });
        }

        Pedal? pedal;

        try
        {
            pedal = await _pedalService.GetPedalById(pedalId, req.HttpContext.RequestAborted);
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Storage operation failed while retrieving pedal {PedalId}", pedalId);

            return new ObjectResult(new ErrorResponse { Error = "An unexpected error occurred while retrieving the pedal." })
            { StatusCode = StatusCodes.Status500InternalServerError };
        }

        if (pedal is null)
        {
            _logger.LogWarning("Pedal {PedalId} not found", pedalId);

            return new NotFoundObjectResult(new ErrorResponse { Error = "Pedal not found." });
        }

        _logger.LogInformation("Retrieved pedal {PedalId}", pedal.Id);

        return new OkObjectResult(pedal);
    }
}
