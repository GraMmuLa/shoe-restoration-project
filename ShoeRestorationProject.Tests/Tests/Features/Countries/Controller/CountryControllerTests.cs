using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Countries;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.Countries.Controller;

public class CountryControllerTests
{
    private readonly MockCountryService _mockCountryService;
    private readonly CountryController _countryController;

    public CountryControllerTests()
    {
        _mockCountryService = new MockCountryService();
        var logger = new Mock<ILogger<CountryController>>();
        _countryController = new CountryController(_mockCountryService.Object, logger.Object);
    }

    private CountryResponse CreateTestCountry()
    {
        return new CountryResponse(1, "Test Country", "IT");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "CountryController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testCountryResponse = CreateTestCountry();

        var countryRequest = new CountryRequest(testCountryResponse.Name, testCountryResponse.IsoCode);

        _mockCountryService.SetupAddAsync(testCountryResponse);

        _ = Assert.IsType<CreatedAtActionResult>(await _countryController.Add(countryRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "CountryController Tests")]
    public async Task Delete_Success_OkObjectResult()
    {
        var testCountryResponse = CreateTestCountry();

        _mockCountryService.SetupDeleteAsync(testCountryResponse);

        var response = Assert.IsType<OkObjectResult>(await _countryController.Delete(testCountryResponse.Id));
        Assert.Equal(testCountryResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockCountryService.SetupGetAllAsync(new List<CountryResponse>());

        Assert.IsType<NoContentResult>((await _countryController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetAll_NotEmptyList_OkObjectResult()
    {
        var expectedResult = new List<CountryResponse>()
        {
            CreateTestCountry(),
            new(2, "Test Country2", "TC")
        };

        _mockCountryService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _countryController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetById_Success_OkObjectResult()
    {
        var expectedResult = CreateTestCountry();

        _mockCountryService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _countryController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var expectedResult = CreateTestCountry();

        var countryRequest = new CountryRequest(expectedResult.Name, expectedResult.IsoCode);

        _mockCountryService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _countryController.Update(expectedResult.Id, countryRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}