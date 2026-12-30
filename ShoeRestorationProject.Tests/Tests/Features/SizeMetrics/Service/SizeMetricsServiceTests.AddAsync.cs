using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SizeMetrics.Service;

public partial class SizeMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns SizeMetricResponse if SizeMetric doesn't exist")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var sizeMetric = CreateTestSizeMetric();
        var sizeMetricRequest = _mapper.Map<SizeMetricRequest>(sizeMetric);

        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        
        _mockSizeMetricRepository.SetupAddAsync(sizeMetric);
        _mockSizeMetricRepository.SetupGetWhenAsync(sizeMetric);
        _mockSizeMetricRepository.SetupExistsWhenAsync(false);

        var actualResult = await _sizeMetricsService.AddAsync(sizeMetricRequest);
        var expectedResult = _mapper.Map<SizeMetricResponse>(sizeMetric);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if SizeMetric already exists")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var sizeMetric = CreateTestSizeMetric();
        var sizeMetricRequest = _mapper.Map<SizeMetricRequest>(sizeMetric);

        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        _mockSizeMetricRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _sizeMetricsService.AddAsync(sizeMetricRequest));
    }
}