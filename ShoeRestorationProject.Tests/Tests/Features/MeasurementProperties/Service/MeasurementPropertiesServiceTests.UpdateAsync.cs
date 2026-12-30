using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementProperties.Service;

public partial class MeasurementPropertiesServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns MeasurementPropertyResponse if id is valid")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var property = CreateTestMeasurementProperty();
        
        var propertyId = property.Id;
        var propertyRequest = new MeasurementPropertyRequest("NewTestPropertyName");
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        _mockMeasurementPropertyRepository.SetupGetWhenAsync(property);
        _mockMeasurementPropertyRepository.SetupUpdate(property);
        
        var actualResult = await _measurementPropertiesService.UpdateAsync(propertyId, propertyRequest);
        var expectedResult = new MeasurementPropertyResponse(propertyId, propertyRequest.Name);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var property = CreateTestMeasurementProperty();

        var propertyId = property.Id + 1;
        var propertyRequest = _mapper.Map<MeasurementPropertyRequest>(property);
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        _mockMeasurementPropertyRepository.SetupGetWhenAsync((MeasurementProperty?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _measurementPropertiesService.UpdateAsync(propertyId, propertyRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other measurement property")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var property1 = CreateTestMeasurementProperty();
        var property2 = new MeasurementProperty
        {
            Id = 2,
            Name = "Property2",
        };
        
        var property1Id = property1.Id;
        var propertyRequest = new MeasurementPropertyRequest("Property2");

        _mockMeasurementPropertyRepository.SetupGetWhenAsync(property1);
        _mockMeasurementPropertyRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _measurementPropertiesService.UpdateAsync(property1Id, propertyRequest));
    }

}