using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.MeasurementMetrics;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.MeasurementMetrics.Controller;

public class MeasurementMetricControllerTests
{
    private readonly MockMeasurementMetricService _mockMeasurementMetricService;
    private readonly MeasurementMetricController _measurementMetricController;

    public MeasurementMetricControllerTests()
    {
        _mockMeasurementMetricService = new MockMeasurementMetricService();
        var logger = new Mock<ILogger<MeasurementMetricController>>();
        _measurementMetricController = new MeasurementMetricController(_mockMeasurementMetricService.Object, logger.Object);
    }

    private MeasurementMetricResponse CreateTestMeasurementMetric()
    {
        return new MeasurementMetricResponse(1, "TestMeasurementMetric");
    }

    private MeasurementMetricRequest CreateTestMeasurementMetricRequest()
    {
        return new MeasurementMetricRequest("TestMeasurementMetric");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "MeasurementMetricController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testMeasurementMetricResponse = CreateTestMeasurementMetric();
        var testMeasurementMetricRequest = CreateTestMeasurementMetricRequest();

        _mockMeasurementMetricService.SetupAddAsync(testMeasurementMetricResponse);

        _ = Assert.IsType<CreatedAtActionResult>(await _measurementMetricController.Add(testMeasurementMetricRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "MeasurementMetricController Tests")]
    public async Task Delete_Success_OkObjectResult()
    {
        var testMeasurementMetricResponse = CreateTestMeasurementMetric();

        _mockMeasurementMetricService.SetupDeleteAsync(testMeasurementMetricResponse);

        var response = Assert.IsType<OkObjectResult>(await _measurementMetricController.Delete(testMeasurementMetricResponse.Id));
        Assert.Equal(testMeasurementMetricResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "MeasurementMetricController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockMeasurementMetricService.SetupGetAllAsync(new List<MeasurementMetricResponse>());

        Assert.IsType<NoContentResult>((await _measurementMetricController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "MeasurementMetricController Tests")]
    public async Task GetAll_NotEmptyList_OkObjectResult()
    {
        var expectedResult = new List<MeasurementMetricResponse>()
        {
            CreateTestMeasurementMetric(),
            new(2, "Test MeasurementMetric 2")
        };

        _mockMeasurementMetricService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _measurementMetricController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "MeasurementMetricController Tests")]
    public async Task GetById_Success_OkObjectResult()
    {
        var expectedResult = CreateTestMeasurementMetric();

        _mockMeasurementMetricService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _measurementMetricController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var expectedResult = CreateTestMeasurementMetric();
        var testMeasurementMetricRequest = CreateTestMeasurementMetricRequest();

        _mockMeasurementMetricService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _measurementMetricController.Update(expectedResult.Id, testMeasurementMetricRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}