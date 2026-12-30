using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SizeMetrics.Service;

public partial class SizeMetricsServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<SizeMetricResponse> with data")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<SizeMetric> sizeMetrics = new List<SizeMetric>()
        {
            new() { Id = 1, Name = "SizeMetric1" },
            new() { Id = 2, Name = "SizeMetric2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        
        _mockSizeMetricRepository.SetupGetAllAsync(sizeMetrics);
        
        var actualResult = await _sizeMetricsService.GetAllAsync();
        var expectedResult = sizeMetrics.Select(sizeMetric=>_mapper.Map<SizeMetricResponse>(sizeMetric)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<SizeMetricResponse>")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<SizeMetric> sizeMetrics = new List<SizeMetric>();
        
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        
        _mockSizeMetricRepository.SetupGetAllAsync(sizeMetrics);
        

        var actualResult = await _sizeMetricsService.GetAllAsync();
        var expectedResult = sizeMetrics.Select(sizeMetric=>_mapper.Map<SizeMetricResponse>(sizeMetric)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}