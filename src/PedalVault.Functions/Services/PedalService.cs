using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public class PedalService : IPedalService
{
    public PedalCreationResult AddPedal(AddPedalRequest request)
    {
        var validationErrors = Validate(request);
        if (validationErrors.Count > 0)
        {
            return PedalCreationResult.Failure(validationErrors);
        }

        var pedal = new Pedal
        {
            Id = Guid.NewGuid(),
            Brand = request.Brand!,
            Model = request.Model!,
            SerialNumber = request.SerialNumber,
            CountryOfManufacture = request.CountryOfManufacture,
            PurchasePrice = request.PurchasePrice,
            Condition = request.Condition,
            HasBox = request.HasBox,
            Notes = request.Notes,
            DateAdded = DateTime.UtcNow,
            Status = "Added"
        };

        return PedalCreationResult.Success(pedal);
    }

    private static IReadOnlyList<string> Validate(AddPedalRequest request)
    {
        var errors = new List<string>();

        if (string.IsNullOrWhiteSpace(request.Brand))
        {
            errors.Add("Brand is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Model))
        {
            errors.Add("Model is required.");
        }

        if (request.PurchasePrice < 0)
        {
            errors.Add("Purchase price cannot be negative.");
        }

        return errors;
    }
}
