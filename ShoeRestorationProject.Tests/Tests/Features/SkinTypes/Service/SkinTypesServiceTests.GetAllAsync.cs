using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SkinTypes.Service;

public partial class SkinTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<SkinTypeResponse> with data")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<SkinType> skinTypes = new List<SkinType>()
        {
            new() { Id = 1, Name = "SkinType1" },
            new() { Id = 2, Name = "SkinType2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        
        _mockSkinTypeRepository.SetupGetAllAsync(skinTypes);
        
        var actualResult = await _skinTypesService.GetAllAsync();
        var expectedResult = skinTypes.Select(skinType=>_mapper.Map<SkinTypeResponse>(skinType)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<SkinTypeResponse>")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<SkinType> skinTypes = new List<SkinType>();
        
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        
        _mockSkinTypeRepository.SetupGetAllAsync(skinTypes);
        

        var actualResult = await _skinTypesService.GetAllAsync();
        var expectedResult = skinTypes.Select(skinType=>_mapper.Map<SkinTypeResponse>(skinType)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}