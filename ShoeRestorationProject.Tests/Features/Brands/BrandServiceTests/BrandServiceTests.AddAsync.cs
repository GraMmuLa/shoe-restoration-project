using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Models;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandServiceTests;

public partial class BrandServiceTests
{
    [Fact(DisplayName = "AddAsync - returns BrandResponse if Brand doesn't exist")]
    [Trait("Category", "BrandService Tests")]
    public async Task AddAsync_BrandNotExists_BrandResponse()
    {
        var brand = CreateTestBrand();

        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupAddAsync(brand);
        _mockBrandRepository.SetupGetByPropertyAsync(brand);
        _mockBrandRepository.SetupExistsByPropertyAsync(false);
        
        var brandRequest = new BrandRequest(brand.Name, brand.Description, brand.CountryId);

        var actualResult = await _brandService.AddAsync(brandRequest);
        var expectedResult = new BrandResponse(brand.Id, brand.Name,
            brand.Description, _mapper.Map<CountryResponse>(brand.Country));
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if Brand already exists")]
    [Trait("Category", "BrandService Tests")]
    public async Task AddAsync_BrandAlreadyExists_UniqueObjectException()
    {
        var brand = CreateTestBrand();

        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockBrandRepository.SetupExistsByPropertyAsync(true);
        
        var brandRequest = new BrandRequest(brand.Name, brand.Description, brand.CountryId);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _brandService.AddAsync(brandRequest));
    }

    [Fact(DisplayName = "AddAsync - Brand without country id throws BadRequestException")]
    [Trait("Category", "BrandService Tests")]
    public async Task AddAsync_BrandWithoutCountryId_BadRequestException()
    {
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        
        _mockCountryService.SetupGetByIdAsyncThrowsNotFoundException();
        
        var brandRequest = new BrandRequest("TestBrand",  null, 0);
        
        await Assert.ThrowsAsync<BadRequestException>(() => _brandService.AddAsync(brandRequest));
    }
}        
