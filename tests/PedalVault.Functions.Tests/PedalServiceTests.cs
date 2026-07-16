using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

public class PedalServiceTests
{
    private readonly PedalService _sut = new();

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
    public void AddPedal_WithValidRequest_ReturnsSuccessWithPedal()
    {
        var result = _sut.AddPedal(ValidRequest());

        Assert.True(result.IsSuccess);
        Assert.NotNull(result.Pedal);
        Assert.Equal("Boss", result.Pedal!.Brand);
        Assert.Equal("RV-3", result.Pedal.Model);
    }

    [Fact]
    public void AddPedal_WithValidRequest_GeneratesNonEmptyId()
    {
        var result = _sut.AddPedal(ValidRequest());

        Assert.NotEqual(Guid.Empty, result.Pedal!.Id);
    }

    [Fact]
    public void AddPedal_WithValidRequest_SetsUtcCreationTimestamp()
    {
        var before = DateTime.UtcNow;

        var result = _sut.AddPedal(ValidRequest());

        var after = DateTime.UtcNow;

        Assert.Equal(DateTimeKind.Utc, result.Pedal!.DateAdded.Kind);
        Assert.InRange(result.Pedal.DateAdded, before, after);
    }

    [Fact]
    public void AddPedal_MissingBrand_FailsValidation()
    {
        var request = ValidRequest();
        request.Brand = null;

        var result = _sut.AddPedal(request);

        Assert.False(result.IsSuccess);
        Assert.Contains("Brand is required.", result.ValidationErrors);
    }

    [Fact]
    public void AddPedal_MissingModel_FailsValidation()
    {
        var request = ValidRequest();
        request.Model = null;

        var result = _sut.AddPedal(request);

        Assert.False(result.IsSuccess);
        Assert.Contains("Model is required.", result.ValidationErrors);
    }

    [Fact]
    public void AddPedal_NegativePurchasePrice_FailsValidation()
    {
        var request = ValidRequest();
        request.PurchasePrice = -1;

        var result = _sut.AddPedal(request);

        Assert.False(result.IsSuccess);
        Assert.Contains("Purchase price cannot be negative.", result.ValidationErrors);
    }
}
