using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementMetrics.Service;

public partial class MeasurementMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns MeasurementMetricResponse if MeasurementMetric doesn't exist")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var metric = CreateTestMeasurementMetric();
        var metricRequest = _mapper.Map<MeasurementMetricRequest>(metric);

        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        
        _mockMeasurementMetricRepository.SetupAddAsync(metric);
        _mockMeasurementMetricRepository.SetupGetWhenAsync(metric);
        _mockMeasurementMetricRepository.SetupExistsWhenAsync(false);

        var actualResult = await _measurementMetricsService.AddAsync(metricRequest);
        var expectedResult = _mapper.Map<MeasurementMetricResponse>(metric);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if MeasurementMetric already exists")]
    [Trait("Category", "MeasurementMetricsService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var metric = CreateTestMeasurementMetric();
        var metricRequest = _mapper.Map<MeasurementMetricRequest>(metric);

        _mockUnitOfWork.SetupExecuteAsync<MeasurementMetric>();
        _mockMeasurementMetricRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _measurementMetricsService.AddAsync(metricRequest));
    }
}