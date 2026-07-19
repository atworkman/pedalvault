using PedalVault.Functions.Models;
using PedalVault.Functions.Services;

namespace PedalVault.Functions.Tests;

public class PedalPhotoServiceTests
{
    private readonly FakePedalRepository _pedalRepository = new();
    private readonly FakeBlobPhotoRepository _blobPhotoRepository = new();
    private readonly PedalPhotoService _sut;
    private readonly Pedal _existingPedal;

    public PedalPhotoServiceTests()
    {
        _sut = new PedalPhotoService(_pedalRepository, _blobPhotoRepository);
        _existingPedal = new Pedal
        {
            Id = Guid.NewGuid(),
            Brand = "Boss",
            Model = "RV-3",
            DateAdded = DateTime.UtcNow,
            Status = "Added"
        };
        _pedalRepository.SavedPedals.Add(_existingPedal);
    }

    private static PedalPhotoUploadRequest CreateRequest(
        string contentType,
        long length = 1024,
        string fileName = "photo.jpg")
    {
        var bytes = new byte[length];
        return new PedalPhotoUploadRequest
        {
            Content = new MemoryStream(bytes),
            ContentType = contentType,
            FileName = fileName,
            Length = length
        };
    }

    [Theory]
    [InlineData("image/jpeg")]
    [InlineData("image/png")]
    [InlineData("image/webp")]
    public async Task UploadPhotoAsync_WithSupportedContentType_Succeeds(string contentType)
    {
        var request = CreateRequest(contentType);

        var result = await _sut.UploadPhotoAsync(_existingPedal.Id, request, CancellationToken.None);

        Assert.Equal(PedalPhotoUploadStatus.Success, result.Status);
        Assert.NotNull(result.Photo);
        Assert.Equal(_existingPedal.Id, result.Photo!.PedalId);
        Assert.Equal(contentType, result.Photo.ContentType);
        Assert.StartsWith($"{_existingPedal.Id}/", result.Photo.BlobName);
        Assert.True(_blobPhotoRepository.WasCalled);
    }

    [Fact]
    public async Task UploadPhotoAsync_WithMissingFile_FailsValidation()
    {
        var result = await _sut.UploadPhotoAsync(_existingPedal.Id, null, CancellationToken.None);

        Assert.Equal(PedalPhotoUploadStatus.ValidationFailed, result.Status);
        Assert.Contains("A file is required.", result.ValidationErrors);
    }

    [Fact]
    public async Task UploadPhotoAsync_WithEmptyFile_FailsValidation()
    {
        var request = CreateRequest("image/jpeg", length: 0);

        var result = await _sut.UploadPhotoAsync(_existingPedal.Id, request, CancellationToken.None);

        Assert.Equal(PedalPhotoUploadStatus.ValidationFailed, result.Status);
        Assert.Contains("File cannot be empty.", result.ValidationErrors);
    }

    [Fact]
    public async Task UploadPhotoAsync_WithUnsupportedContentType_FailsValidation()
    {
        var request = CreateRequest("application/pdf");

        var result = await _sut.UploadPhotoAsync(_existingPedal.Id, request, CancellationToken.None);

        Assert.Equal(PedalPhotoUploadStatus.ValidationFailed, result.Status);
        Assert.Contains(
            "Unsupported content type. Allowed types: image/jpeg, image/png, image/webp.",
            result.ValidationErrors);
    }

    [Fact]
    public async Task UploadPhotoAsync_WithOversizedFile_FailsValidation()
    {
        var request = CreateRequest("image/jpeg", length: (10 * 1024 * 1024) + 1);

        var result = await _sut.UploadPhotoAsync(_existingPedal.Id, request, CancellationToken.None);

        Assert.Equal(PedalPhotoUploadStatus.ValidationFailed, result.Status);
        Assert.Contains("File exceeds the maximum allowed size of 10 MB.", result.ValidationErrors);
    }

    [Fact]
    public async Task UploadPhotoAsync_WithMissingPedal_ReturnsPedalNotFound()
    {
        var request = CreateRequest("image/jpeg");

        var result = await _sut.UploadPhotoAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.Equal(PedalPhotoUploadStatus.PedalNotFound, result.Status);
    }

    [Fact]
    public async Task UploadPhotoAsync_WhenValidationFails_DoesNotCallBlobRepository()
    {
        var request = CreateRequest("application/pdf");

        await _sut.UploadPhotoAsync(_existingPedal.Id, request, CancellationToken.None);

        Assert.False(_blobPhotoRepository.WasCalled);
    }

    [Fact]
    public async Task UploadPhotoAsync_WhenPedalNotFound_DoesNotCallBlobRepository()
    {
        var request = CreateRequest("image/jpeg");

        await _sut.UploadPhotoAsync(Guid.NewGuid(), request, CancellationToken.None);

        Assert.False(_blobPhotoRepository.WasCalled);
    }

    [Fact]
    public async Task UploadPhotoAsync_PassesCancellationTokenToPedalRepository()
    {
        using var cts = new CancellationTokenSource();
        var request = CreateRequest("image/jpeg");

        await _sut.UploadPhotoAsync(_existingPedal.Id, request, cts.Token);

        Assert.Equal(cts.Token, _pedalRepository.LastCancellationToken);
    }

    [Fact]
    public async Task UploadPhotoAsync_PassesCancellationTokenToBlobRepository()
    {
        using var cts = new CancellationTokenSource();
        var request = CreateRequest("image/jpeg");

        await _sut.UploadPhotoAsync(_existingPedal.Id, request, cts.Token);

        Assert.Equal(cts.Token, _blobPhotoRepository.LastCancellationToken);
    }
}
