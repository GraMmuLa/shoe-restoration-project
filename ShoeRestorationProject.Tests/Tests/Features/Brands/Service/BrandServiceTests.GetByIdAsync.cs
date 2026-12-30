using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Brands.Service;

public partial class BrandServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns BrandResponse if id is valid")]
    [Trait("Category", "BrandService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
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
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<Brand>();
        _mockBrandRepository.SetupGetWhenAsync((Brand?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _brandService.GetByIdAsync(requestId));
    }

}