using Azure;
using Azure.Data.Tables;

namespace PedalVault.Functions.Models;

public class PedalTableEntity : ITableEntity
{
    public string PartitionKey { get; set; } = string.Empty;

    public string RowKey { get; set; } = string.Empty;

    public DateTimeOffset? Timestamp { get; set; }

    public ETag ETag { get; set; }

    public string Brand { get; set; } = string.Empty;

    public string Model { get; set; } = string.Empty;

    public string? SerialNumber { get; set; }

    public string? CountryOfManufacture { get; set; }

    // Stored as an invariant-culture string: Table Storage has no decimal EDM type, and
    // Azure.Data.Tables silently returns 0 when a strongly-typed decimal property is read back.
    // Nullable because rows written before this property existed have it missing entirely.
    public string? PurchasePrice { get; set; }

    public string? Condition { get; set; }

    public bool HasBox { get; set; }

    public string? Notes { get; set; }

    public DateTime DateAdded { get; set; }

    public string Status { get; set; } = string.Empty;
}
