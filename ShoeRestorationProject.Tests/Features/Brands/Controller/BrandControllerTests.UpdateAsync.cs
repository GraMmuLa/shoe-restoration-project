using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Brands.Controller;

public partial class BrandControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult with BrandResponse if id is valid")]
    [Trait("Category", "BrandController Tests")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var brandResponse = CreateTestBrandResponse();
        var brandRequest = new BrandRequest("New Brand Name",
            "New Brand Description", 1);

        _mockBrandService.SetupUpdateAsync(brandResponse);

        var actualResult = Assert.IsType<OkObjectResult>(await _brandController
            .UpdateAsync(brandResponse.Id, brandRequest));
        var actualBrandResponse = Assert.IsType<BrandResponse>(actualResult.Value);

        Assert.Equal(brandResponse, actualBrandResponse);
    }

    [Fact(DisplayName = "UpdateAsync - returns NotFoundResult if id is invalid")]
    [Trait("Category", "BrandController Tests")]
    public async Task UpdateAsync_NotFound_NotFoundObjectResult() 
    {
        var brandRequest = new BrandRequest("New Brand Name",
            "New Brand Description", 1);

        _mockBrandService.SetupUpdateAsyncThrowsNotFoundException();

        Assert.IsType<NotFoundResult>(await _brandController.UpdateAsync(1, brandRequest));
    }

    [Fact(DisplayName = "UpdateAsync - returns UniqueObjectException if object with this name alreadyExists")]
    [Trait("Category", "BrandController Tests")]
    public async Task UpdateAsync_UniqueObjectException_BadRequestResult()
    {
        var brandRequest = new BrandRequest("New Brand Name",
            "New Brand Description", 1);

        _mockBrandService.SetupUpdateAsyncThrowsUniqueObjectException();

        Assert.IsType<BadRequestObjectResult>(await _brandController.UpdateAsync(1, brandRequest));
    }
}
