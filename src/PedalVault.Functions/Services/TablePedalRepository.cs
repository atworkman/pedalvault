using System.Globalization;
using Azure.Data.Tables;
using PedalVault.Functions.Models;

namespace PedalVault.Functions.Services;

public class TablePedalRepository : IPedalRepository
{
    private const string PartitionKeyValue = "PEDAL";

    private readonly TableClient _tableClient;

    public TablePedalRepository(TableClient tableClient)
    {
        _tableClient = tableClient;
    }

    public Task AddAsync(Pedal pedal, CancellationToken cancellationToken)
    {
        var entity = ToEntity(pedal);

        return _tableClient.AddEntityAsync(entity, cancellationToken);
    }

    public async Task<IReadOnlyList<Pedal>> GetAllAsync(CancellationToken cancellationToken)
    {
        var pedals = new List<Pedal>();

        await foreach (var entity in _tableClient.QueryAsync<PedalTableEntity>(
            filter: entity => entity.PartitionKey == PartitionKeyValue,
            cancellationToken: cancellationToken))
        {
            pedals.Add(ToPedal(entity));
        }

        return pedals;
    }

    public async Task<Pedal?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var response = await _tableClient.GetEntityIfExistsAsync<PedalTableEntity>(
            PartitionKeyValue,
            id.ToString(),
            cancellationToken: cancellationToken);

        return response.HasValue ? ToPedal(response.Value!) : null;
    }

    private static PedalTableEntity ToEntity(Pedal pedal) => new()
    {
        PartitionKey = PartitionKeyValue,
        RowKey = pedal.Id.ToString(),
        Brand = pedal.Brand,
        Model = pedal.Model,
        SerialNumber = pedal.SerialNumber,
        CountryOfManufacture = pedal.CountryOfManufacture,
        PurchasePrice = pedal.PurchasePrice.ToString(CultureInfo.InvariantCulture),
        Condition = pedal.Condition,
        HasBox = pedal.HasBox,
        Notes = pedal.Notes,
        DateAdded = pedal.DateAdded,
        Status = pedal.Status
    };

    private static Pedal ToPedal(PedalTableEntity entity) => new()
    {
        Id = Guid.Parse(entity.RowKey),
        Brand = entity.Brand,
        Model = entity.Model,
        SerialNumber = entity.SerialNumber,
        CountryOfManufacture = entity.CountryOfManufacture,
        PurchasePrice = ParsePurchasePrice(entity.PurchasePrice),
        Condition = entity.Condition,
        HasBox = entity.HasBox,
        Notes = entity.Notes,
        DateAdded = DateTime.SpecifyKind(entity.DateAdded, DateTimeKind.Utc),
        Status = entity.Status
    };

    private static decimal ParsePurchasePrice(string? value) =>
        decimal.TryParse(value, NumberStyles.Number, CultureInfo.InvariantCulture, out var purchasePrice)
            ? purchasePrice
            : 0m;
}
