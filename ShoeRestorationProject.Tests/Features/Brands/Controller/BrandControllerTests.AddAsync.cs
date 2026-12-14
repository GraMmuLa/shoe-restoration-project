using Microsoft.AspNetCore.Mvc;
using Microsoft.VisualBasic;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Brands.Controller;

public partial class BrandControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "AddAsync returns CreatedAtRouteResult if requested brand created successfully")]
    [Trait("Category", "BrandController Tests")]
    public async Task AddAsync_Success_CreatedAtRouteResult()
    {
        var brandResponse = CreateTestBrandResponse();
        var brandRequest = new BrandRequest("Test Brand", "Test Description", 1);

        _mockBrandService.SetupAddAsync(brandResponse);

        var actualResult =
            Assert.IsType<CreatedAtRouteResult>(await _brandController.AddAsync(brandRequest));

        var actualResultValue = actualResult.Value;
        Assert.NotNull(actualResultValue);
        Assert.Equal(brandResponse, actualResultValue);
    }

    [Fact(DisplayName = "AddAsync returns Problem with status code 409 if service throws UniqueObjectException")]
    [Trait("Category", "BrandController Tests")]
    public async Task AddAsync_UniqueObject_ConflictObjectResult()
    {
        var brandRequest = new BrandRequest("Test Brand", "Test Description", 1);

        _mockBrandService.SetupAddAsyncThrowsUniqueObjectException();

        Assert.IsType<ConflictObjectResult>(await _brandController.AddAsync(brandRequest));
    }
    
    [Fact(DisplayName = "AddAsync returns BadRequestObjectResult if service throws BadRequestException")]
    [Trait("Category", "BrandController Tests")]
    public async Task AddAsync_BadRequestException_ProblemWithStatusCode409()
    {
        var brandRequest = new BrandRequest("Test Brand", "Test Description", 1);

        _mockBrandService.SetupAddAsyncThrowsBadRequestException();

        Assert.IsType<BadRequestObjectResult>(await _brandController.AddAsync(brandRequest));
    }
}
