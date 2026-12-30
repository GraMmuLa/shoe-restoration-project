using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementMetrics.Service;

public partial class MeasurementMetricsServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns MeasurementMetricResponse if id is valid")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var metric = CreateTestMeasurementMetric();
        
        var metricId = metric.Id;
        var metricRequest = _mapper.Map<MeasurementMetricRequest>(metric);
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        _mockMeasurementMetricRepository.SetupGetWhenAsync(metric);
        _mockMeasurementMetricRepository.SetupUpdate(metric);
        
        var actualResult = await _measurementMetricsService.UpdateAsync(metricId, metricRequest);
        var expectedResult = _mapper.Map<MeasurementMetricResponse>(metric);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var metric = CreateTestMeasurementMetric();

        var metricId = metric.Id + 1;
        var metricRequest = _mapper.Map<MeasurementMetricRequest>(metric);
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        _mockMeasurementMetricRepository.SetupGetWhenAsync((MeasurementMetric?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _measurementMetricsService.UpdateAsync(metricId, metricRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other measurement metric")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var metric1 = CreateTestMeasurementMetric();
        var metric2 = new MeasurementMetric
        {
            Id = 2,
            Name = "Metric2",
        };
        
        var metric1Id = metric1.Id;
        var metricRequest = _mapper.Map<MeasurementMetricRequest>(metric2);

        _mockMeasurementMetricRepository.SetupGetWhenAsync(metric1);
        _mockMeasurementMetricRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _measurementMetricsService.UpdateAsync(metric1Id, metricRequest));
    }

}