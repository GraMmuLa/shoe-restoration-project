using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Features.SizeMetrics;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.SizeMetrics.Controller;

public class SizeMetricControllerTests
{
    private readonly MockSizeMetricService _mockSizeMetricService;
    private readonly SizeMetricController _sizeMetricController;

    public SizeMetricControllerTests()
    {
        _mockSizeMetricService = new MockSizeMetricService();
        var logger = new Mock<ILogger<SizeMetricController>>();
        _sizeMetricController = new SizeMetricController(_mockSizeMetricService.Object, logger.Object);
    }

    private SizeMetricResponse CreateTestSizeMetric()
    {
        return new SizeMetricResponse(1, "TestSizeMetric");
    }

    private CountryResponse CreateTestCountry()
    {
        return new CountryResponse(1, "Test Country", "IT");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "SizeMetricController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testSizeMetricResponse = CreateTestSizeMetric();

        var sizeMetricRequest = new SizeMetricRequest(testSizeMetricResponse.Name);

        _mockSizeMetricService.SetupAddAsync(testSizeMetricResponse);
        
        _ = Assert.IsType<CreatedAtActionResult>(await _sizeMetricController.Add(sizeMetricRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "SizeMetricController Tests")]
    public async Task Delete_Success_OKObjectResult()
    {
        var testSizeMetricResponse = CreateTestSizeMetric();

        _mockSizeMetricService.SetupDeleteAsync(testSizeMetricResponse);
        
        var response = Assert.IsType<OkObjectResult>(await _sizeMetricController.Delete(testSizeMetricResponse.Id));
        Assert.Equal(testSizeMetricResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "SizeMetricController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockSizeMetricService.SetupGetAllAsync(new List<SizeMetricResponse>());

        Assert.IsType<NoContentResult>((await _sizeMetricController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "SizeMetricController Tests")]
    public async Task GetAll_NotEmptyList_OKObjectResult()
    {
        var expectedResult = new List<SizeMetricResponse>()
        {
            CreateTestSizeMetric(),
            new(2, "Test Size Metric 2")
        };

        _mockSizeMetricService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _sizeMetricController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "SizeMetricController Tests")]
    public async Task GetById_Success_OKObjectResult()
    {
        var expectedResult = CreateTestSizeMetric();

        _mockSizeMetricService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _sizeMetricController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OKObjectResult()
    {
        var expectedResult = CreateTestSizeMetric();
        
        var sizeMetricRequest = new SizeMetricRequest(expectedResult.Name);

        _mockSizeMetricService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _sizeMetricController.Update(expectedResult.Id, sizeMetricRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}