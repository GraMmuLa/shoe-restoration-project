using System.Drawing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Tests.Features.Colors.ColorControllerTests;

public partial class ColorControllerTests
{
    [Fact(DisplayName = "GetAllAsync returns OkObjectResult and correct list if list is not empty")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetAllAsync_NotEmpty_OkObjectResult()
    {
        var colorResponses = new List<ColorResponse>
        {
            new ColorResponse(1, "Color1"),
            new ColorResponse(2, "Color2")
        };

        _mockColorService.SetupGetAllAsync(colorResponses);

        var response = Assert.IsType<OkObjectResult>((await _colorController.GetAllAsync()).Result);
        var actualResult = Assert.IsType<IList<ColorResponse>>(response.Value, exactMatch: false);

        Assert.Equal(colorResponses, actualResult);
    }

    [Fact(DisplayName = "GetAllAsync returns NoContentResult if list is empty")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetAllAsync_Empty_NoContentResult()
    {

        _mockColorService.SetupGetAllAsync(new List<ColorResponse>());

        var response = Assert.IsType<NoContentResult>((await _colorController.GetAllAsync()).Result);

        Assert.Equal(StatusCodes.Status204NoContent, response.StatusCode);
    }
}
