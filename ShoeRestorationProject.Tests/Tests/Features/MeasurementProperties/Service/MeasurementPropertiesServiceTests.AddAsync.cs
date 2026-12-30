using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementProperties.Service;

public partial class MeasurementPropertiesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns MeasurementPropertyResponse if MeasurementProperty doesn't exist")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var property = CreateTestMeasurementProperty();
        var propertyRequest = _mapper.Map<MeasurementPropertyRequest>(property);

        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        
        _mockMeasurementPropertyRepository.SetupAddAsync(property);
        _mockMeasurementPropertyRepository.SetupGetWhenAsync(property);
        _mockMeasurementPropertyRepository.SetupExistsWhenAsync(false);

        var actualResult = await _measurementPropertiesService.AddAsync(propertyRequest);
        var expectedResult = _mapper.Map<MeasurementPropertyResponse>(property);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if MeasurementProperty already exists")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var property = CreateTestMeasurementProperty();
        var propertyRequest = _mapper.Map<MeasurementPropertyRequest>(property);

        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        _mockMeasurementPropertyRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _measurementPropertiesService.AddAsync(propertyRequest));
    }
}