using Azure.Data.Tables;
using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

// Requires the Azurite storage emulator running locally (UseDevelopmentStorage=true).
// A fake IPedalRepository cannot reproduce this bug class: it only surfaces once a
// value is actually round-tripped through the Azure Table Storage wire format.
[Trait("Category", "Integration")]
public class TablePedalRepositoryTests : IAsyncLifetime
{
    private const string ConnectionString = "UseDevelopmentStorage=true";

    private readonly string _tableName = $"PedalsTest{Guid.NewGuid():N}";
    private TableClient _tableClient = null!;
    private TablePedalRepository _sut = null!;

    public async Task InitializeAsync()
    {
        var serviceClient = new TableServiceClient(ConnectionString);
        _tableClient = serviceClient.GetTableClient(_tableName);
        await _tableClient.CreateIfNotExistsAsync();
        _sut = new TablePedalRepository(_tableClient);
    }

    public async Task DisposeAsync()
    {
        await _tableClient.DeleteAsync();
    }

    private static Pedal CreatePedal(decimal purchasePrice) => new()
    {
        Id = Guid.NewGuid(),
        Brand = "Boss",
        Model = "RV-3",
        PurchasePrice = purchasePrice,
        DateAdded = DateTime.UtcNow,
        Status = "Added"
    };

    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_RoundTripsPurchasePriceWithCents()
    {
        var pedal = CreatePedal(230.55m);

        await _sut.AddAsync(pedal, CancellationToken.None);
        var retrieved = await _sut.GetByIdAsync(pedal.Id, CancellationToken.None);

        Assert.NotNull(retrieved);
        Assert.Equal(230.55m, retrieved!.PurchasePrice);
    }

    [Fact]
    public async Task AddAsync_ThenGetAllAsync_RoundTripsPurchasePriceWithCents()
    {
        var pedal = CreatePedal(199.99m);

        await _sut.AddAsync(pedal, CancellationToken.None);
        var all = await _sut.GetAllAsync(CancellationToken.None);

        var retrieved = Assert.Single(all);
        Assert.Equal(199.99m, retrieved.PurchasePrice);
    }

    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_RoundTripsZeroPurchasePrice()
    {
        var pedal = CreatePedal(0m);

        await _sut.AddAsync(pedal, CancellationToken.None);
        var retrieved = await _sut.GetByIdAsync(pedal.Id, CancellationToken.None);

        Assert.NotNull(retrieved);
        Assert.Equal(0m, retrieved!.PurchasePrice);
    }

    [Fact]
    public async Task GetByIdAsync_WithNullStoredPurchasePrice_DoesNotThrowAndDefaultsToZero()
    {
        var rowKey = Guid.NewGuid().ToString();
        await _tableClient.AddEntityAsync(new PedalTableEntity
        {
            PartitionKey = "PEDAL",
            RowKey = rowKey,
            Brand = "Boss",
            Model = "RV-3",
            PurchasePrice = null,
            DateAdded = DateTime.UtcNow,
            Status = "Added"
        });

        var retrieved = await _sut.GetByIdAsync(Guid.Parse(rowKey), CancellationToken.None);

        Assert.NotNull(retrieved);
        Assert.Equal(0m, retrieved!.PurchasePrice);
    }

    [Fact]
    public async Task GetByIdAsync_WithMissingPurchasePriceProperty_DoesNotThrowAndDefaultsToZero()
    {
        var rowKey = Guid.NewGuid().ToString();
        var rawEntity = new TableEntity("PEDAL", rowKey)
        {
            { "Brand", "Boss" },
            { "Model", "RV-3" },
            { "Status", "Added" }
        };
        await _tableClient.AddEntityAsync(rawEntity);

        var retrieved = await _sut.GetByIdAsync(Guid.Parse(rowKey), CancellationToken.None);

        Assert.NotNull(retrieved);
        Assert.Equal(0m, retrieved!.PurchasePrice);
    }

    [Fact]
    public async Task GetByIdAsync_WithInvalidStoredPurchasePrice_DoesNotThrowAndDefaultsToZero()
    {
        var rowKey = Guid.NewGuid().ToString();
        await _tableClient.AddEntityAsync(new PedalTableEntity
        {
            PartitionKey = "PEDAL",
            RowKey = rowKey,
            Brand = "Boss",
            Model = "RV-3",
            PurchasePrice = "not-a-number",
            DateAdded = DateTime.UtcNow,
            Status = "Added"
        });

        var retrieved = await _sut.GetByIdAsync(Guid.Parse(rowKey), CancellationToken.None);

        Assert.NotNull(retrieved);
        Assert.Equal(0m, retrieved!.PurchasePrice);
    }

    [Fact]
    public async Task GetAllAsync_WithMixOfValidAndNullPurchasePrices_DoesNotThrow()
    {
        var validPedal = CreatePedal(230.50m);
        await _sut.AddAsync(validPedal, CancellationToken.None);

        var nullPriceRowKey = Guid.NewGuid().ToString();
        await _tableClient.AddEntityAsync(new PedalTableEntity
        {
            PartitionKey = "PEDAL",
            RowKey = nullPriceRowKey,
            Brand = "TC Electronic",
            Model = "Ditto",
            PurchasePrice = null,
            DateAdded = DateTime.UtcNow,
            Status = "Added"
        });

        var all = await _sut.GetAllAsync(CancellationToken.None);

        Assert.Equal(2, all.Count);
        Assert.Equal(230.50m, all.Single(p => p.Id == validPedal.Id).PurchasePrice);
        Assert.Equal(0m, all.Single(p => p.Id == Guid.Parse(nullPriceRowKey)).PurchasePrice);
    }
}
