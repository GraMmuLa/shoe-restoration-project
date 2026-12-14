using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Brands.Controller;

public partial class BrandControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "GetByIdAsync - returns OkObjectResult with BrandResponse if id is valid")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetByIdAsync_Success_OkObjectResult()
    {
        var brand = CreateTestBrandResponse();

        _mockBrandService.SetupGetByIdAsync(brand);

        var result = Assert.IsType<OkObjectResult>((await _brandController.GetByIdAsync(brand.Id)).Result);

        var actualValue = Assert.IsType<BrandResponse>(result.Value);

        Assert.Equal(brand, actualValue);
    }

    [Fact(DisplayName = "GetByIdAsync - returns NotFoundResult if id is invalid")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetByIdAsync_NotFound_NotFoundObjectResult()
    {
        _mockBrandService.SetupGetByIdAsyncThrowsNotFoundException();

        Assert.IsType<NotFoundResult>((await _brandController.GetByIdAsync(1)).Result);
    }
}
