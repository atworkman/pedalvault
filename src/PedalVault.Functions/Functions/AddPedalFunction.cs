using System.Text.Json;
using Azure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Functions;

public class AddPedalFunction
{
    private readonly IPedalService _pedalService;
    private readonly ILogger<AddPedalFunction> _logger;

    public AddPedalFunction(IPedalService pedalService, ILogger<AddPedalFunction> logger)
    {
        _pedalService = pedalService;
        _logger = logger;
    }

    [Function("AddPedal")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "pedals")] HttpRequest req)
    {
        AddPedalRequest? request;

        try
        {
            request = await req.ReadFromJsonAsync<AddPedalRequest>(req.HttpContext.RequestAborted);
        }
        catch (JsonException)
        {
            _logger.LogWarning("Received malformed JSON for pedal creation request.");
            return new BadRequestObjectResult(new ValidationErrorResponse
            {
                Error = "Validation failed.",
                Details = new[] { "Request body must be valid JSON." }
            });
        }

        request ??= new AddPedalRequest();

        PedalCreationResult result;

        try
        {
            result = await _pedalService.AddPedal(request, req.HttpContext.RequestAborted);
        }
        catch (RequestFailedException ex)
        {
            _logger.LogError(
                ex,
                "Storage operation failed while adding pedal {Brand} {Model}",
                request.Brand,
                request.Model);

            return new ObjectResult(new ValidationErrorResponse
            {
                Error = "An unexpected error occurred while saving the pedal.",
                Details = Array.Empty<string>()
            })
            { StatusCode = StatusCodes.Status500InternalServerError };
        }

        if (!result.IsSuccess)
        {
            _logger.LogWarning(
                "Pedal creation failed validation for {Brand} {Model}",
                request.Brand,
                request.Model);

            return new BadRequestObjectResult(new ValidationErrorResponse
            {
                Error = "Validation failed.",
                Details = result.ValidationErrors
            });
        }

        _logger.LogInformation(
            "Added pedal {PedalId} {Brand} {Model}",
            result.Pedal!.Id,
            result.Pedal.Brand,
            result.Pedal.Model);

        return new ObjectResult(result.Pedal) { StatusCode = StatusCodes.Status201Created };
    }
}
