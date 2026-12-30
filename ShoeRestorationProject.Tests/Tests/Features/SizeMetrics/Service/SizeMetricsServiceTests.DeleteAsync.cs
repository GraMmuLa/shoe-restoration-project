using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SizeMetrics.Service;

public partial class SizeMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns SizeMetricResponse if sizeMetricId is valid")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var sizeMetric = CreateTestSizeMetric();

        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        
        _mockSizeMetricRepository.SetupGetWhenAsync(sizeMetric);
        _mockSizeMetricRepository.SetupDelete(sizeMetric);
        
        var actualResult = await _sizeMetricsService.DeleteAsync(sizeMetric.Id);
        var expectedResult = _mapper.Map<SizeMetricResponse>(sizeMetric);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if sizeMetricId is invalid")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var sizeMetric = CreateTestSizeMetric();
        
        var sizeMetricId = sizeMetric.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        _mockSizeMetricRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _sizeMetricsService.DeleteAsync(sizeMetricId));
    }
}