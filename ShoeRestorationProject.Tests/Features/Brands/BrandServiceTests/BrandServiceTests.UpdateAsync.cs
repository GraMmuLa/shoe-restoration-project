using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Models;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandServiceTests;

public partial class BrandServiceTests
{
    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "BrandService Tests")]
    public async Task UpdateAsync_ValidId_ThrowsNotFoundException()
    {
        var brand = CreateTestBrand();

        var brandId = brand.Id + 1;
        var brandRequest = new BrandRequest(brand.Name, brand.Description, brand.CountryId);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetByPropertyAsync(null);

        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.UpdateAsync(brandId, brandRequest));
    }

    [Fact(DisplayName = "UpdateAsync - returns BrandResponse if id is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task UpdateAsync_ValidId_ReturnsBrandResponse()
    {
        var brand = CreateTestBrand();
        
        var brandId = brand.Id;
        var brandRequest = new BrandRequest("NewTestBrandName", "NewTestBrandDescription", 1);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetByPropertyAsync(brand);
        _mockBrandRepository.SetupUpdate(brand);
        
        var actualResult = await _brandService.UpdateAsync(brandId, brandRequest);
        var expectedResult = new BrandResponse(brandId, brandRequest.Name, brandRequest.Description,
            _mapper.Map<CountryResponse>(brand.Country));
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other brand")]
    [Trait("Category", "BrandService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var brand1 = CreateTestBrand();
        
        var brandRequest = new BrandRequest("Brand2", "NewTestBrandDescription", 1);

        _mockBrandRepository.SetupGetByPropertyAsync(brand1);
        _mockBrandRepository.SetupExistsByPropertyAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _brandService.UpdateAsync(brand1.Id, brandRequest));
    }
}