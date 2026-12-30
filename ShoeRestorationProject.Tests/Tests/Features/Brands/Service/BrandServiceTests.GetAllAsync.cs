using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Brands.Service;

public partial class BrandServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<BrandResponse> with data")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<Brand> brands = new List<Brand>()
        {
            new() { Id = 1, Name = "Brand1" },
            new() { Id = 2, Name = "Brand2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupGetAllAsync(brands);
        
        var actualResult = await _brandService.GetAllAsync();
        var expectedResult = brands.Select(brand=>_mapper.Map<BrandResponse>(brand)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<BrandResponse>")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<Brand> brands = new List<Brand>();
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupGetAllAsync(brands);
        

        var actualResult = await _brandService.GetAllAsync();
        var expectedResult = brands.Select(brand=>_mapper.Map<BrandResponse>(brand)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}