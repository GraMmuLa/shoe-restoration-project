using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementProperties.Service;

public partial class MeasurementPropertiesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns MeasurementPropertyResponse if propertyId is valid")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var property = CreateTestMeasurementProperty();

        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        
        _mockMeasurementPropertyRepository.SetupGetWhenAsync(property);
        _mockMeasurementPropertyRepository.SetupDelete(property);
        
        var actualResult = await _measurementPropertiesService.DeleteAsync(property.Id);
        var expectedResult = _mapper.Map<MeasurementPropertyResponse>(property);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if propertyId is invalid")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var property = CreateTestMeasurementProperty();
        
        var propertyId = property.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        _mockMeasurementPropertyRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _measurementPropertiesService.DeleteAsync(propertyId));
    }
}