using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.ShoeTypes.Service;

public partial class ShoeTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<ShoeTypeResponse> with data")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<ShoeType> shoeTypes = new List<ShoeType>()
        {
            new() { Id = 1, Name = "ShoeType1" },
            new() { Id = 2, Name = "ShoeType2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        
        _mockShoeTypeRepository.SetupGetAllAsync(shoeTypes);
        
        var actualResult = await _shoeTypesService.GetAllAsync();
        var expectedResult = shoeTypes.Select(shoeType=>_mapper.Map<ShoeTypeResponse>(shoeType)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<ShoeTypeResponse>")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<ShoeType> shoeTypes = new List<ShoeType>();
        
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        
        _mockShoeTypeRepository.SetupGetAllAsync(shoeTypes);
        

        var actualResult = await _shoeTypesService.GetAllAsync();
        var expectedResult = shoeTypes.Select(shoeType=>_mapper.Map<ShoeTypeResponse>(shoeType)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}