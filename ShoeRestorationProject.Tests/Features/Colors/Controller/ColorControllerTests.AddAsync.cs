using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Colors.Controller;

public partial class ColorControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "AddAsync returns CreatedAtRouteResult if object was added successfully")]
    [Trait("Category", "ColorController Tests")]
    public async Task AddAsync_Success_CreatedAtRouteResult()
    {
        var colorResponse = new ColorResponse(1, "Test Color");

        _mockColorService.SetupAddAsync(colorResponse);

        var colorRequest = new ColorRequest(colorResponse.Name);

        var response = Assert.IsType<CreatedAtRouteResult>(
            await _colorController.AddAsync(colorRequest));
        
        Assert.Equal(colorResponse, response.Value);
    }

    [Fact(DisplayName = "AddAsync returns ConflictObjectResult if service throws UniqueObjectException")]
    [Trait("Category", "ColorControllerTests")]
    public async Task AddAsync_UniqueObject_ConflictObjectResult()
    {
        _mockColorService.SetupAddAsyncThrowsUniqueObjectException();

        var colorRequest = new ColorRequest("Test Color");

        var response = Assert.IsType<ConflictObjectResult>(await _colorController.AddAsync(colorRequest));
        Assert.Equal(StatusCodes.Status409Conflict, response.StatusCode);
    }

    [Fact(DisplayName = "AddAsync returns BadRequestObjectResult if service throws BadRequestException")]
    [Trait("Category", "ColorControllerTests")]
    public async Task AddAsync_BadRequest_BadRequestObjectResult()
    {
        _mockColorService.SetupAddAsyncThrowsBadRequestException();

        var colorRequest = new ColorRequest("Test Color");

        var response = Assert.IsType<BadRequestObjectResult>(await _colorController.AddAsync(colorRequest));
        Assert.Equal(StatusCodes.Status400BadRequest, response.StatusCode);
    }
}
