namespace PedalVault.Functions.Models;

public class AddPedalRequest
{
    public string? Brand { get; set; }

    public string? Model { get; set; }

    public string? SerialNumber { get; set; }

    public string? CountryOfManufacture { get; set; }

    public decimal PurchasePrice { get; set; }

    public string? Condition { get; set; }

    public bool HasBox { get; set; }

    public string? Notes { get; set; }
}
