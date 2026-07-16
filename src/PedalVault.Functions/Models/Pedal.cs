namespace PedalVault.Functions.Models;

public class Pedal
{
    public required Guid Id { get; set; }

    public required string Brand { get; set; }

    public required string Model { get; set; }

    public string? SerialNumber { get; set; }

    public string? CountryOfManufacture { get; set; }

    public decimal PurchasePrice { get; set; }

    public string? Condition { get; set; }

    public bool HasBox { get; set; }

    public string? Notes { get; set; }

    public required DateTime DateAdded { get; set; }

    public required string Status { get; set; }
}
