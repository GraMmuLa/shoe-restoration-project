using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementProperties.Service;

public partial class MeasurementPropertiesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns MeasurementPropertyResponse if id is valid")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var property = CreateTestMeasurementProperty();
        var expectedResult = _mapper.Map<MeasurementPropertyResponse>(property);
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        _mockMeasurementPropertyRepository.SetupGetWhenAsync(property);
        
        var actualResult = await _measurementPropertiesService.GetByIdAsync(property.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        _mockMeasurementPropertyRepository.SetupGetWhenAsync((MeasurementProperty?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _measurementPropertiesService.GetByIdAsync(requestId));
    }

}