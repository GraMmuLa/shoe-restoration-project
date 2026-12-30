using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Brands;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.Brands.Controller;

public class BrandControllerTests
{
    private readonly MockBrandService _mockBrandService;
    private readonly BrandController _brandController;

    public BrandControllerTests()
    {
        _mockBrandService = new MockBrandService();
        var logger = new Mock<ILogger<BrandController>>();
        _brandController = new BrandController(_mockBrandService.Object, logger.Object);
    }

    private BrandResponse CreateTestBrand()
    {
        return new BrandResponse(1, "TestBrand", null,
            new CountryResponse(1, "Test Country", "IT"));
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "BrandController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testBrandResponse = CreateTestBrand();

        var brandRequest = new BrandRequest(testBrandResponse.Name,
            testBrandResponse.Description, testBrandResponse.Country.Id);

        _mockBrandService.SetupAddAsync(testBrandResponse);
        
        _ = Assert.IsType<CreatedAtActionResult>(await _brandController.Add(brandRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "BrandController Tests")]
    public async Task Delete_Success_OkObjectResult()
    {
        var testBrandResponse = CreateTestBrand();

        _mockBrandService.SetupDeleteAsync(testBrandResponse);
        
        var response = Assert.IsType<OkObjectResult>(await _brandController.Delete(testBrandResponse.Id));
        Assert.Equal(testBrandResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockBrandService.SetupGetAllAsync(new List<BrandResponse>());

        Assert.IsType<NoContentResult>((await _brandController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetAll_NotEmptyList_OkObjectResult()
    {
        var expectedResult = new List<BrandResponse>()
        {
            CreateTestBrand(),
            new(2, "Test Brand 2", null,
                new CountryResponse(2, "Test Country2", "TC"))
        };

        _mockBrandService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _brandController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetById_Success_OkObjectResult()
    {
        var expectedResult = CreateTestBrand();

        _mockBrandService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _brandController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var expectedResult = CreateTestBrand();
        
        var brandRequest = new BrandRequest(expectedResult.Name,
            expectedResult.Description, expectedResult.Country.Id);

        _mockBrandService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _brandController.Update(expectedResult.Id, brandRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}
