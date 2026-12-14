using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Colors.Controller;

public partial class ColorControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "DeleteAsync returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "ColorController Tests")]
    public async Task DeleteAsync_Success_OkObjectResult()
    {
        var colorResponse = new ColorResponse(1, "Test Color");

        _mockColorService.SetupDeleteAsync(colorResponse);

        var response = Assert.IsType<OkObjectResult>(await _colorController.DeleteAsync(colorResponse.Id));
        var actualResult = response.Value;

        Assert.Equal(colorResponse, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync returns NotFoundObjectResult if object was not found")]
    [Trait("Category", "ColorController Tests")]
    public async Task DeleteAsync_NotFound_NotFoundObjectResult()
    {
        _mockColorService.SetupDeleteAsyncThrowsNotFoundException();

        var invalidId = 1;
        var response = Assert.IsType<NotFoundObjectResult>(
            await _colorController.DeleteAsync(invalidId));
        
        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
    }
}
