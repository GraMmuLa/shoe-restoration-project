using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandServiceTests;

public partial class BrandServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns BrandResponse if id is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetByIdAsync_ValidId_ReturnsBrandResponse()
    {
        var brand = CreateTestBrand();
        var expectedResult = _mapper.Map<BrandResponse>(brand);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetWhenAsync(brand);
        
        var actualResult = await _brandService.GetByIdAsync(brand.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetByIdAsync_InvalidId_ThrowsNotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetWhenAsync((Brand?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.GetByIdAsync(requestId));
    }

}