using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Brands.Service;

public partial class BrandServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns BrandResponse if brandId is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var brand = CreateTestBrand();

        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupGetWhenAsync(brand);
        _mockBrandRepository.SetupDelete(brand);
        
        var actualResult = await _brandService.DeleteAsync(brand.Id);
        var expectedResult = _mapper.Map<BrandResponse>(brand);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if brandId is invalid")]
    [Trait("Category", "BrandService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var brand = CreateTestBrand();
        
        var brandId = brand.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.DeleteAsync(brandId));
    }
}