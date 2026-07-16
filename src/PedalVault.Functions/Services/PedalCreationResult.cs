using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public class PedalCreationResult
{
    private PedalCreationResult(Pedal? pedal, IReadOnlyList<string> validationErrors)
    {
        Pedal = pedal;
        ValidationErrors = validationErrors;
    }

    public bool IsSuccess => Pedal is not null;

    public Pedal? Pedal { get; }

    public IReadOnlyList<string> ValidationErrors { get; }

    public static PedalCreationResult Success(Pedal pedal) =>
        new(pedal, Array.Empty<string>());

    public static PedalCreationResult Failure(IReadOnlyList<string> validationErrors) =>
        new(null, validationErrors);
}
