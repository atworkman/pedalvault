using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Functions;

public class GetAllPedalsFunction
{
    private readonly IPedalService _pedalService;
    private readonly ILogger<GetAllPedalsFunction> _logger;

    public GetAllPedalsFunction(IPedalService pedalService, ILogger<GetAllPedalsFunction> logger)
    {
        _pedalService = pedalService;
        _logger = logger;
    }

    [Function("GetAllPedals")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "get", Route = "pedals")] HttpRequest req)
    {
        IReadOnlyList<Pedal> pedals;

        try
        {
            pedals = await _pedalService.GetAllPedals(req.HttpContext.RequestAborted);
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(ex, "Storage operation failed while retrieving all pedals");

            return new ObjectResult(new ErrorResponse { Error = "An unexpected error occurred while retrieving pedals." })
            { StatusCode = StatusCodes.Status500InternalServerError };
        }

        _logger.LogInformation("Retrieved {PedalCount} pedals", pedals.Count);

        return new OkObjectResult(pedals);
    }
}
