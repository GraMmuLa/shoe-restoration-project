using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.MeasurementProperties;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.MeasurementProperties.Controller;

public class MeasurementPropertyControllerTests
{
    private readonly MockMeasurementPropertyService _mockMeasurementPropertyService;
    private readonly MeasurementPropertyController _measurementPropertyController;

    public MeasurementPropertyControllerTests()
    {
        _mockMeasurementPropertyService = new MockMeasurementPropertyService();
        var logger = new Mock<ILogger<MeasurementPropertyController>>();
        _measurementPropertyController = new MeasurementPropertyController(_mockMeasurementPropertyService.Object, logger.Object);
    }

    private MeasurementPropertyResponse CreateTestMeasurementProperty()
    {
        return new MeasurementPropertyResponse(1, "TestMeasurementProperty");
    }

    private MeasurementPropertyRequest CreateTestMeasurementPropertyRequest()
    {
        return new MeasurementPropertyRequest("TestMeasurementProperty");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "MeasurementPropertyController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testMeasurementPropertyResponse = CreateTestMeasurementProperty();
        var testMeasurementPropertyRequest = CreateTestMeasurementPropertyRequest();

        _mockMeasurementPropertyService.SetupAddAsync(testMeasurementPropertyResponse);

        _ = Assert.IsType<CreatedAtActionResult>(await _measurementPropertyController.Add(testMeasurementPropertyRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "MeasurementPropertyController Tests")]
    public async Task Delete_Success_OkObjectResult()
    {
        var testMeasurementPropertyResponse = CreateTestMeasurementProperty();

        _mockMeasurementPropertyService.SetupDeleteAsync(testMeasurementPropertyResponse);

        var response = Assert.IsType<OkObjectResult>(await _measurementPropertyController.Delete(testMeasurementPropertyResponse.Id));
        Assert.Equal(testMeasurementPropertyResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "MeasurementPropertyController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockMeasurementPropertyService.SetupGetAllAsync(new List<MeasurementPropertyResponse>());

        Assert.IsType<NoContentResult>((await _measurementPropertyController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "MeasurementPropertyController Tests")]
    public async Task GetAll_NotEmptyList_OkObjectResult()
    {
        var expectedResult = new List<MeasurementPropertyResponse>()
        {
            CreateTestMeasurementProperty(),
            new(2, "Test MeasurementProperty 2")
        };

        _mockMeasurementPropertyService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _measurementPropertyController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "MeasurementPropertyController Tests")]
    public async Task GetById_Success_OkObjectResult()
    {
        var expectedResult = CreateTestMeasurementProperty();

        _mockMeasurementPropertyService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _measurementPropertyController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var expectedResult = CreateTestMeasurementProperty();
        var testMeasurementPropertyRequest = CreateTestMeasurementPropertyRequest();

        _mockMeasurementPropertyService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _measurementPropertyController.Update(expectedResult.Id, testMeasurementPropertyRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}