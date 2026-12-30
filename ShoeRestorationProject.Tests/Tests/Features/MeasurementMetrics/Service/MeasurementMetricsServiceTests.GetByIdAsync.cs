using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementMetrics.Service;

public partial class MeasurementMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns MeasurementMetricResponse if id is valid")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var metric = CreateTestMeasurementMetric();
        var expectedResult = _mapper.Map<MeasurementMetricResponse>(metric);
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        _mockMeasurementMetricRepository.SetupGetWhenAsync(metric);
        
        var actualResult = await _measurementMetricsService.GetByIdAsync(metric.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        _mockMeasurementMetricRepository.SetupGetWhenAsync((MeasurementMetric?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _measurementMetricsService.GetByIdAsync(requestId));
    }

}