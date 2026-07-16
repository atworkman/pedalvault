using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

public class PedalServiceTests
{
    private readonly FakePedalRepository _repository = new();
    private readonly PedalService _sut;

    public PedalServiceTests()
    {
        _sut = new PedalService(_repository);
    }

    private static AddPedalRequest ValidRequest() => new()
    {
        Brand = "Boss",
        Model = "RV-3",
        SerialNumber = "ZG04419",
        CountryOfManufacture = "Taiwan",
        PurchasePrice = 230,
        Condition = "Excellent",
        HasBox = true,
        Notes = "Includes original paperwork"
    };

    [Fact]
    public async Task AddPedal_WithValidRequest_ReturnsSuccessWithPedal()
    {
        var result = await _sut.AddPedal(ValidRequest(), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Pedal);
        Assert.Equal("Boss", result.Pedal!.Brand);
        Assert.Equal("RV-3", result.Pedal.Model);
    }

    [Fact]
    public async Task AddPedal_WithValidRequest_GeneratesNonEmptyId()
    {
        var result = await _sut.AddPedal(ValidRequest(), CancellationToken.None);

        Assert.NotEqual(Guid.Empty, result.Pedal!.Id);
    }

    [Fact]
    public async Task AddPedal_WithValidRequest_SetsUtcCreationTimestamp()
    {
        var before = DateTime.UtcNow;

        var result = await _sut.AddPedal(ValidRequest(), CancellationToken.None);

        var after = DateTime.UtcNow;

        Assert.Equal(DateTimeKind.Utc, result.Pedal!.DateAdded.Kind);
        Assert.InRange(result.Pedal.DateAdded, before, after);
    }

    [Fact]
    public async Task AddPedal_WithValidRequest_PersistsPedalViaRepository()
    {
        var result = await _sut.AddPedal(ValidRequest(), CancellationToken.None);

        var savedPedal = Assert.Single(_repository.SavedPedals);
        Assert.Equal(result.Pedal!.Id, savedPedal.Id);
    }

    [Fact]
    public async Task AddPedal_WithCentsInPurchasePrice_PersistsExactValue()
    {
        var request = ValidRequest();
        request.PurchasePrice = 230.55m;

        var result = await _sut.AddPedal(request, CancellationToken.None);

        Assert.Equal(230.55m, result.Pedal!.PurchasePrice);
        Assert.Equal(230.55m, Assert.Single(_repository.SavedPedals).PurchasePrice);
    }

    [Fact]
    public async Task GetPedalById_ReturnsExactPurchasePriceWithCents()
    {
        var pedal = CreatePedal("Boss", "RV-3", DateTime.UtcNow);
        pedal.PurchasePrice = 199.99m;
        _repository.SavedPedals.Add(pedal);

        var result = await _sut.GetPedalById(pedal.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(199.99m, result!.PurchasePrice);
    }

    [Fact]
    public async Task AddPedal_WithValidRequest_PassesCancellationTokenToRepository()
    {
        using var cts = new CancellationTokenSource();

        await _sut.AddPedal(ValidRequest(), cts.Token);

        Assert.Equal(cts.Token, _repository.LastCancellationToken);
    }

    [Fact]
    public async Task AddPedal_MissingBrand_FailsValidation()
    {
        var request = ValidRequest();
        request.Brand = null;

        var result = await _sut.AddPedal(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Brand is required.", result.ValidationErrors);
    }

    [Fact]
    public async Task AddPedal_MissingBrand_DoesNotCallRepository()
    {
        var request = ValidRequest();
        request.Brand = null;

        await _sut.AddPedal(request, CancellationToken.None);

        Assert.Empty(_repository.SavedPedals);
    }

    [Fact]
    public async Task AddPedal_MissingModel_FailsValidation()
    {
        var request = ValidRequest();
        request.Model = null;

        var result = await _sut.AddPedal(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Model is required.", result.ValidationErrors);
    }

    [Fact]
    public async Task AddPedal_MissingModel_DoesNotCallRepository()
    {
        var request = ValidRequest();
        request.Model = null;

        await _sut.AddPedal(request, CancellationToken.None);

        Assert.Empty(_repository.SavedPedals);
    }

    [Fact]
    public async Task AddPedal_NegativePurchasePrice_FailsValidation()
    {
        var request = ValidRequest();
        request.PurchasePrice = -1;

        var result = await _sut.AddPedal(request, CancellationToken.None);

        Assert.False(result.IsSuccess);
        Assert.Contains("Purchase price cannot be negative.", result.ValidationErrors);
    }

    [Fact]
    public async Task AddPedal_NegativePurchasePrice_DoesNotCallRepository()
    {
        var request = ValidRequest();
        request.PurchasePrice = -1;

        await _sut.AddPedal(request, CancellationToken.None);

        Assert.Empty(_repository.SavedPedals);
    }

    [Fact]
    public async Task GetAllPedals_ReturnsAllStoredPedals()
    {
        _repository.SavedPedals.AddRange(new[]
        {
            CreatePedal("Boss", "RV-3", DateTime.UtcNow.AddDays(-2)),
            CreatePedal("TC Electronic", "Ditto", DateTime.UtcNow.AddDays(-1))
        });

        var result = await _sut.GetAllPedals(CancellationToken.None);

        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetAllPedals_WithNoPedals_ReturnsEmptyCollection()
    {
        var result = await _sut.GetAllPedals(CancellationToken.None);

        Assert.Empty(result);
    }

    [Fact]
    public async Task GetAllPedals_OrdersByDateAddedDescending()
    {
        var oldest = CreatePedal("Boss", "RV-3", DateTime.UtcNow.AddDays(-2));
        var middle = CreatePedal("TC Electronic", "Ditto", DateTime.UtcNow.AddDays(-1));
        var newest = CreatePedal("Strymon", "BigSky", DateTime.UtcNow);

        _repository.SavedPedals.AddRange(new[] { oldest, newest, middle });

        var result = await _sut.GetAllPedals(CancellationToken.None);

        Assert.Equal(new[] { newest.Id, middle.Id, oldest.Id }, result.Select(pedal => pedal.Id));
    }

    [Fact]
    public async Task GetAllPedals_PassesCancellationTokenToRepository()
    {
        using var cts = new CancellationTokenSource();

        await _sut.GetAllPedals(cts.Token);

        Assert.Equal(cts.Token, _repository.LastCancellationToken);
    }

    [Fact]
    public async Task GetPedalById_WithExistingId_ReturnsPedal()
    {
        var pedal = CreatePedal("Boss", "RV-3", DateTime.UtcNow);
        _repository.SavedPedals.Add(pedal);

        var result = await _sut.GetPedalById(pedal.Id, CancellationToken.None);

        Assert.NotNull(result);
        Assert.Equal(pedal.Id, result!.Id);
    }

    [Fact]
    public async Task GetPedalById_WithUnknownId_ReturnsNull()
    {
        var result = await _sut.GetPedalById(Guid.NewGuid(), CancellationToken.None);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetPedalById_PassesCancellationTokenToRepository()
    {
        using var cts = new CancellationTokenSource();

        await _sut.GetPedalById(Guid.NewGuid(), cts.Token);

        Assert.Equal(cts.Token, _repository.LastCancellationToken);
    }

    private static Pedal CreatePedal(string brand, string model, DateTime dateAdded) => new()
    {
        Id = Guid.NewGuid(),
        Brand = brand,
        Model = model,
        PurchasePrice = 100,
        DateAdded = dateAdded,
        Status = "Added"
    };
}
