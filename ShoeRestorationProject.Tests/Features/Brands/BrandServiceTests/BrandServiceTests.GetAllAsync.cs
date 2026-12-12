using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandServiceTests;

public partial class BrandServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<BrandResponse> with data")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetAll_NotEmptyCollection_ReturnsAllBrands()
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
    public async Task GetAll_EmptyCollection_ReturnsEmptyCollection()
    {
        IList<Brand> brands = new List<Brand>();
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupGetAllAsync(brands);
        

        var actualResult = await _brandService.GetAllAsync();
        var expectedResult = brands.Select(brand=>_mapper.Map<BrandResponse>(brand)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}