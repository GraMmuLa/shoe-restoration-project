using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Brands.Controller;

public partial class BrandControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "GetAllAsync - returns OkObjectResult with IList<BrandResponse> with data if brands exist")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetAllAsync_NotEmptyList_OkObjectResult()
    {
        IList<BrandResponse> brands = new List<BrandResponse>()
        {
            new BrandResponse(1, "Brand 1", "Brand 1 description",
                new CountryResponse(1, "Country 1", "CO")),
            new BrandResponse(2, "Brand 2", "Brand 2 description",
                new CountryResponse(2, "Country 2", "CT")),
            new BrandResponse(3, "Brand 3", "Brand 3 description",
                new CountryResponse(1, "Country 1", "CO")),
        };

        _mockBrandService.SetupGetAllAsync(brands);

        var response = Assert.IsType<OkObjectResult>((await _brandController.GetAllAsync()).Result);
        var actualResult = Assert.IsType<IList<BrandResponse>>(response.Value, exactMatch: false);

        Assert.Equal(brands, actualResult);
    }

    [Fact(DisplayName = "GetAllAsync - returns NoContentResult if no brand found")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetAllAsync_EmptyList_NoContentResult()
    
    {
        IList<BrandResponse> brands = new List<BrandResponse>();

        _mockBrandService.SetupGetAllAsync(brands);

        var response = Assert.IsType<NoContentResult>((await _brandController.GetAllAsync()).Result);

        Assert.Equal(StatusCodes.Status204NoContent, response.StatusCode);
    }

    [Fact(DisplayName = "GetAllAsync - returns StatusCode(500) if service throws unexpected exception")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetAllAsync_Exception_StatusCode500()
    {
        _mockBrandService.SetupGetAllAsyncThrowsException();

        var response = Assert.IsType<ObjectResult>((await _brandController.GetAllAsync()).Result);

        Assert.Equal(StatusCodes.Status500InternalServerError, response.StatusCode);
    }
}
