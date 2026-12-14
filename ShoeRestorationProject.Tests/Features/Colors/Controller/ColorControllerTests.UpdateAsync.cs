using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;
using Xunit.Sdk;

namespace ShoeRestorationProject.Tests.Features.Colors.Controller;

public partial class ColorControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "UpdateAsync returns OkObjectResult if object was updated successfully")]
    [Trait("Category", "ColorController Tests")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var colorResponse = new ColorResponse(1, "Test Color");

        _mockColorService.SetupUpdateAsync(colorResponse);

        var colorRequest = new ColorRequest(colorResponse.Name);
        var response = Assert.IsType<OkObjectResult>(
            await _colorController.UpdateAsync(colorResponse.Id, colorRequest));

        var actualResult = response.Value;
        Assert.Equal(colorResponse, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync returns NotFoundObjectResult if object was not found")]
    [Trait("Category", "ColorController Tests")]
    public async Task UpdateAsync_NotFound_NotFoundObjectResult()
    {
        _mockColorService.SetupUpdateAsyncThrowsNotFoundException();

        var colorRequest = new ColorRequest("Test Color");
        var invalidId = 2;

        var response = Assert.IsType<NotFoundObjectResult>(
            await _colorController.UpdateAsync(invalidId, colorRequest));

        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
    }

    [Fact(DisplayName = "UpdateAsync returns ConflictObjectResult if service throws UniqueObjectException")]
    [Trait("Category", "ColorController Tests")]
    public async Task UpdateAsync_NameAlreadyExists_ConflictObjectResult()
    {
        _mockColorService.SetupUpdateAsyncThrowsUniqueObjectException();

        var colorRequest = new ColorRequest("Test Color");
        var invalidId = 2;

        var response = Assert.IsType<ConflictObjectResult>(
            await _colorController.UpdateAsync(invalidId, colorRequest));

        Assert.Equal(StatusCodes.Status409Conflict, response.StatusCode);
    }
}
