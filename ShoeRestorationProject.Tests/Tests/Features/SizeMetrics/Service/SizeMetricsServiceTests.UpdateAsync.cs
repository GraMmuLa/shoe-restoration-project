using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SizeMetrics.Service;

public partial class SizeMetricsServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns SizeMetricResponse if id is valid")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var sizeMetric = CreateTestSizeMetric();
        
        var sizeMetricId = sizeMetric.Id;
        var sizeMetricRequest = new SizeMetricRequest("NewTestSizeMetricName");
        
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        _mockSizeMetricRepository.SetupGetWhenAsync(sizeMetric);
        _mockSizeMetricRepository.SetupUpdate(sizeMetric);
        
        var actualResult = await _sizeMetricsService.UpdateAsync(sizeMetricId, sizeMetricRequest);
        var expectedResult = new SizeMetricResponse(sizeMetricId, sizeMetricRequest.Name);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
        var sizeMetric = CreateTestSizeMetric();

        var sizeMetricId = sizeMetric.Id + 1;
        var sizeMetricRequest = _mapper.Map<SizeMetricRequest>(sizeMetric);
        
        _mockUnitOfWork.SetupExecuteAsync<SizeMetric>();
        _mockSizeMetricRepository.SetupGetWhenAsync((SizeMetric?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _sizeMetricsService.UpdateAsync(sizeMetricId, sizeMetricRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if sizeMetric name already exists in other size metric")]
    [Trait("Category", "SizeMetricsService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var sizeMetric1 = CreateTestSizeMetric();
        var sizeMetric2 = new SizeMetric
        {
            Id = 2,
            Name = "SizeMetric2"
        };
        
        var sizeMetric1Id = sizeMetric1.Id;
        var sizeMetricRequest = new SizeMetricRequest("SizeMetric2");

        _mockSizeMetricRepository.SetupGetWhenAsync(sizeMetric1);
        _mockSizeMetricRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _sizeMetricsService.UpdateAsync(sizeMetric1Id, sizeMetricRequest));
    }

}