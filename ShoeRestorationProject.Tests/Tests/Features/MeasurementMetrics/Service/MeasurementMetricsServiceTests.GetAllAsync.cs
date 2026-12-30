using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementMetrics.Service;

public partial class MeasurementMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<MeasurementMetricResponse> with data")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<MeasurementMetric> metrics = new List<MeasurementMetric>()
        {
            new() { Id = 1, Name = "Metric1" },
            new() { Id = 2, Name = "Metric2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        
        _mockMeasurementMetricRepository.SetupGetAllAsync(metrics);
        
        var actualResult = await _measurementMetricsService.GetAllAsync();
        var expectedResult = metrics.Select(metric=>_mapper.Map<MeasurementMetricResponse>(metric)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<MeasurementMetricResponse>")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<MeasurementMetric> metrics = new List<MeasurementMetric>();
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        
        _mockMeasurementMetricRepository.SetupGetAllAsync(metrics);
        

        var actualResult = await _measurementMetricsService.GetAllAsync();
        var expectedResult = metrics.Select(metric=>_mapper.Map<MeasurementMetricResponse>(metric)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}