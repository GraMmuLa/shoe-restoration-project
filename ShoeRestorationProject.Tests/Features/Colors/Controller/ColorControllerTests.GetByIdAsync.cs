using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Colors.Controller;

public partial class ColorControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "GetByIdAsync returns OkObjectResult with correct coloResponse if id is valid")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetByIdAsync_Success_OkObjectResult()
    {
        var colorResponse = new ColorResponse(1, "Test Response");

        _mockColorService.SetupGetByIdAsync(colorResponse);

        var response = Assert.IsType<OkObjectResult>(
            (await _colorController.GetByIdAsync(colorResponse.Id)).Result);

        var actualResult = Assert.IsType<ColorResponse>(response.Value);

        Assert.Equal(colorResponse, actualResult);
    }

    [Fact(DisplayName = "GetByIdAsync returns NotFoundResult if id is invalid")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetByIdAsync_NotFound_NotFoundObjectResult()
    {
        _mockColorService.SetupGetByIdAsyncThrowsNotFoundException();

        var invalidId = 2;
        var response = Assert.IsType<NotFoundObjectResult>(
            (await _colorController.GetByIdAsync(invalidId)).Result);

        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
    }
}
