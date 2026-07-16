namespace PedalVault.Functions.Models;

public class ValidationErrorResponse
{
    public required string Error { get; set; }

    public required IReadOnlyList<string> Details { get; set; }
}
