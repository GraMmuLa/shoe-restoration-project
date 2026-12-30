using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementProperties.Service;

public partial class MeasurementPropertiesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<MeasurementPropertyResponse> with data")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<MeasurementProperty> properties = new List<MeasurementProperty>()
        {
            new() { Id = 1, Name = "Property1" },
            new() { Id = 2, Name = "Property2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        
        _mockMeasurementPropertyRepository.SetupGetAllAsync(properties);
        
        var actualResult = await _measurementPropertiesService.GetAllAsync();
        var expectedResult = properties.Select(property=>_mapper.Map<MeasurementPropertyResponse>(property)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<MeasurementPropertyResponse>")]
    [Trait("Category", "MeasurementPropertiesService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<MeasurementProperty> properties = new List<MeasurementProperty>();
        
        _mockUnitOfWork.SetupExecuteAsync<MeasurementProperty>();
        
        _mockMeasurementPropertyRepository.SetupGetAllAsync(properties);
        

        var actualResult = await _measurementPropertiesService.GetAllAsync();
        var expectedResult = properties.Select(property=>_mapper.Map<MeasurementPropertyResponse>(property)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}