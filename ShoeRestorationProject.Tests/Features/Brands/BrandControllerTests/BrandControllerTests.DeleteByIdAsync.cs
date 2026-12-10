using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandControllerTests;

public partial class BrandControllerTests
{
    [Fact(DisplayName = "DeleteByIdAsync - returns OkObjectResult with BrandResponse " +
        "of a deleted brand if id is valid")]
    [Trait("Category", "BrandController Tests")]
    public async Task DeleteByIdAsync_ValidId_OkObjectResult()
    {
        var brandResponse = CreateTestBrandResponse();
        var brandResponseId = brandResponse.Id;

        _mockBrandService.SetupDeleteAsync(brandResponse);

        var actualResult = Assert.IsType<OkObjectResult>(await _brandController.DeleteAsync(brandResponseId));
        var actualBrandResponse = Assert.IsType<BrandResponse>(actualResult.Value);

        Assert.Equal(actualBrandResponse, brandResponse);
    }

    [Fact(DisplayName = "DeleteByIdAsync - returns NotFoundResult if id is invalid")]
    [Trait("Category", "BrandController Tests")]
    public async Task DeleteByIdAsync_InvalidId_NotFoundResult()
    {
        var brandId = 1;

        _mockBrandService.SetupDeleteAsyncThrowsNotFoundException();

        Assert.IsType<NotFoundResult>(await _brandController.DeleteAsync(brandId));
    }
}
