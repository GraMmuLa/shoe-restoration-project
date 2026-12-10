using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Models;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandServiceTests;

public partial class BrandServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns BrandResponse if brandId is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task DeleteAsync_ValidId_ReturnsBrandResponse()
    {
        var brand = CreateTestBrand();

        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupGetByPropertyAsync(brand);
        _mockBrandRepository.SetupDelete(brand);
        
        var actualResult = await _brandService.DeleteAsync(brand.Id);
        var expectedResult = _mapper.Map<BrandResponse>(brand);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if brandId is invalid")]
    [Trait("Category", "BrandService Tests")]
    public async Task DeleteAsync_InvalidId_ThrowsNotFoundException()
    {
        var brand = CreateTestBrand();
        
        var brandId = brand.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupExistsByPropertyAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.DeleteAsync(brandId));
    }

    [Fact(DisplayName = "DeleteAsync - returns BrandResponse if BrandRequest is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task DeleteAsync_BrandNotExists_ReturnBrandResponse()
    {
        var brand = CreateTestBrand();

        var brandRequest = new BrandRequest(brand.Name, brand.Description, brand.CountryId);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupExistsByPropertyAsync(true);
        _mockBrandRepository.SetupDelete(brand);

        var actualResult = await _brandService.DeleteAsync(brandRequest);
        var expectedResult = _mapper.Map<BrandResponse>(brand);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if BrandRequest is invalid")]
    [Trait("Category", "BrandService Tests")]
    public async Task DeleteAsync_BrandAlreadyExists_ThrowsNotFoundException()
    {
        var brand = CreateTestBrand();

        var brandRequest = new BrandRequest(brand.Name, brand.Description, brand.CountryId);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupExistsByPropertyAsync(false);

        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.DeleteAsync(brandRequest));
    }
}