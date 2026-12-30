using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Colors;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.Colors.Controller;

public class ColorControllerTests
{
    private readonly MockColorService _mockColorService;
    private readonly ColorController _colorController;

    public ColorControllerTests()
    {
        _mockColorService = new MockColorService();
        var logger = new Mock<ILogger<ColorController>>();
        _colorController = new ColorController(_mockColorService.Object, logger.Object);
    }

    private ColorResponse CreateTestColor()
    {
        return new ColorResponse(1, "TestColor");
    }

    private ColorRequest CreateTestColorRequest()
    {
        return new ColorRequest("TestColor");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "ColorController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testColorResponse = CreateTestColor();
        var testColorRequest = CreateTestColorRequest();

        _mockColorService.SetupAddAsync(testColorResponse);

        _ = Assert.IsType<CreatedAtActionResult>(await _colorController.Add(testColorRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "ColorController Tests")]
    public async Task Delete_Success_OkObjectResult()
    {
        var testColorResponse = CreateTestColor();

        _mockColorService.SetupDeleteAsync(testColorResponse);

        var response = Assert.IsType<OkObjectResult>(await _colorController.Delete(testColorResponse.Id));
        Assert.Equal(testColorResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockColorService.SetupGetAllAsync(new List<ColorResponse>());

        Assert.IsType<NoContentResult>((await _colorController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetAll_NotEmptyList_OkObjectResult()
    {
        var expectedResult = new List<ColorResponse>()
        {
            CreateTestColor(),
            new(2, "Test Color 2")
        };

        _mockColorService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _colorController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "ColorController Tests")]
    public async Task GetById_Success_OkObjectResult()
    {
        var expectedResult = CreateTestColor();

        _mockColorService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _colorController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var expectedResult = CreateTestColor();
        var testColorRequest = CreateTestColorRequest();

        _mockColorService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _colorController.Update(expectedResult.Id, testColorRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}