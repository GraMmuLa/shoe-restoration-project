using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SizeMetrics.Service;

public partial class SizeMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns SizeMetricResponse if id is valid")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var sizeMetric = CreateTestSizeMetric();
        var expectedResult = _mapper.Map<SizeMetricResponse>(sizeMetric);
        
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        _mockSizeMetricRepository.SetupGetWhenAsync(sizeMetric);
        
        var actualResult = await _sizeMetricsService.GetByIdAsync(sizeMetric.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        _mockSizeMetricRepository.SetupGetWhenAsync((SizeMetric?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _sizeMetricsService.GetByIdAsync(requestId));
    }

}