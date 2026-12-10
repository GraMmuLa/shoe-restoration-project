using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Models;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandServiceTests;

public partial class BrandServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns BrandResponse if id is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetByIdAsync_ValidId_ReturnsBrandResponse()
    {
        var brand = CreateTestBrand();
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetByPropertyAsync(brand);
        
        var actualResult = await _brandService.GetByIdAsync(1);
        var expectedResult = _mapper.Map<BrandResponse>(brand);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetByIdAsync_InvalidId_ThrowsNotFoundException()
    {
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetByPropertyAsync( null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.GetByIdAsync(2));
    }
}