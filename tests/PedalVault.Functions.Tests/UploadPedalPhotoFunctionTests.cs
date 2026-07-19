using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging.Abstractions;
using PedalVault.Functions.Functions;
using PedalVault.Functions.Models;

namespace PedalVault.Functions.Tests;

public class UploadPedalPhotoFunctionTests
{
    private readonly FakePedalPhotoService _pedalPhotoService = new();
    private readonly UploadPedalPhotoFunction _sut;

    public UploadPedalPhotoFunctionTests()
    {
        _sut = new UploadPedalPhotoFunction(_pedalPhotoService, NullLogger<UploadPedalPhotoFunction>.Instance);
    }

    [Fact]
    public async Task Run_WithInvalidPedalId_ReturnsBadRequestAndDoesNotCallService()
    {
        var context = new DefaultHttpContext();

        var result = await _sut.Run(context.Request, "not-a-guid");

        var badRequest = Assert.IsType<BadRequestObjectResult>(result);
        var body = Assert.IsType<ValidationErrorResponse>(badRequest.Value);
        Assert.Equal("Validation failed.", body.Error);
        Assert.False(_pedalPhotoService.WasCalled);
    }
}
