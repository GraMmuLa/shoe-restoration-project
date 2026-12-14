using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Brands.Service;

public partial class BrandServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns BrandResponse if id is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var brand = CreateTestBrand();
        
        var brandId = brand.Id;
        var brandRequest = new BrandRequest("NewTestBrandName", "NewTestBrandDescription", 1);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetWhenAsync(brand);
        _mockBrandRepository.SetupUpdate(brand);
        
        var actualResult = await _brandService.UpdateAsync(brandId, brandRequest);
        var expectedResult = new BrandResponse(brandId, brandRequest.Name, brandRequest.Description,
            _mapper.Map<CountryResponse>(brand.Country));
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "BrandService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var brand = CreateTestBrand();

        var brandId = brand.Id + 1;
        var brandRequest = _mapper.Map<BrandRequest>(brand);
        
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetWhenAsync((Brand?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.UpdateAsync(brandId, brandRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other brand")]
    [Trait("Category", "BrandService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var brand1 = CreateTestBrand();
        var brand2 = new Brand
        {
            Id = 2,
            Name = "Brand2",
            CountryId = 1
        };
        
        var brand1Id = brand1.Id;
        var brandRequest = new BrandRequest("Brand2", "NewTestBrandDescription", 1);

        _mockBrandRepository.SetupGetWhenAsync(brand1);
        _mockBrandRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _brandService.UpdateAsync(brand1Id, brandRequest));
    }

}