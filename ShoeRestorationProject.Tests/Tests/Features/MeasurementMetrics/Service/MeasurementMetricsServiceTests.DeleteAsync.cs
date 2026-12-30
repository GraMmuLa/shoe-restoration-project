using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementMetrics.Service;

public partial class MeasurementMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns MeasurementMetricResponse if metricId is valid")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var metric = CreateTestMeasurementMetric();

        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        
        _mockMeasurementMetricRepository.SetupGetWhenAsync(metric);
        _mockMeasurementMetricRepository.SetupDelete(metric);
        
        var actualResult = await _measurementMetricsService.DeleteAsync(metric.Id);
        var expectedResult = _mapper.Map<MeasurementMetricResponse>(metric);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if metricId is invalid")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var metric = CreateTestMeasurementMetric();
        
        var metricId = metric.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        _mockMeasurementMetricRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _measurementMetricsService.DeleteAsync(metricId));
    }
}