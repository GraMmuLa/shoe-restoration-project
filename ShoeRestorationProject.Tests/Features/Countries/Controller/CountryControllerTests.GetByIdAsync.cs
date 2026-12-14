using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Features.Countries;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Countries.Controller;

public partial class CountryControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "GetByIdAsync returns OkObjectResult with correct coloResponse if id is valid")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetByIdAsync_Success_OkObjectResult()
    {
        var countryResponse = new CountryResponse(1, "Italy", "IT");

        _mockCountryService.SetupGetByIdAsync(countryResponse);

        var response = Assert.IsType<OkObjectResult>(
            (await _countryController.GetByIdAsync(countryResponse.Id)).Result);

        var actualResult = Assert.IsType<CountryResponse>(response.Value);

        Assert.Equal(countryResponse, actualResult);
    }

    [Fact(DisplayName = "GetByIdAsync returns NotFoundResult if id is invalid")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetByIdAsync_NotFound_NotFoundObjectResult()
    {
        _mockCountryService.SetupGetByIdAsyncThrowsNotFoundException();

        var invalidId = 2;
        var response = Assert.IsType<NotFoundObjectResult>(
            (await _countryController.GetByIdAsync(invalidId)).Result);

        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
    }
}
