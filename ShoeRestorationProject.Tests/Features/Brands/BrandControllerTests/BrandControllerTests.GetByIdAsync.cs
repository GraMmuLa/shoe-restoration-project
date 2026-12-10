using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandControllerTests;

public partial class BrandControllerTests
{
    [Fact(DisplayName = "GetByIdAsync - returns OkObjectResult with BrandResponse if id is valid")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetByIdAsync_ValidId_OkObjectResult()
    {
        var brand = CreateTestBrandResponse();

        _mockBrandService.SetupGetByIdAsync(brand);

        var result = Assert.IsType<OkObjectResult>((await _brandController.GetByIdAsync(brand.Id)).Result);

        var actualValue = Assert.IsType<BrandResponse>(result.Value);

        Assert.Equal(brand, actualValue);
    }

    [Fact(DisplayName = "GetByIdAsync - returns NotFoundResult if id is invalid")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundResult()
    {
        _mockBrandService.SetupGetByIdAsyncThrowsNotFoundException();

        Assert.IsType<NotFoundResult>((await _brandController.GetByIdAsync(1)).Result);
    }
}
