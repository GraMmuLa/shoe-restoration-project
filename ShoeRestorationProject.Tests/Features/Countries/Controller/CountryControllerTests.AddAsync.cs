using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Countries.Controller;

public partial class CountryControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "AddAsync returns CreatedAtRouteResult if object was added successfully")]
    [Trait("Category", "CountryController Tests")]
    public async Task AddAsync_Success_CreatedAtRouteResult()
    {
        var countryResponse = new CountryResponse(1, "Italy", "IT");

        _mockCountryService.SetupAddAsync(countryResponse);

        var countryRequest = new CountryRequest(countryResponse.Name, countryResponse.IsoCode);

        var response = Assert.IsType<CreatedAtRouteResult>(
            await _countryController.AddAsync(countryRequest));
        
        Assert.Equal(countryResponse, response.Value);
    }

    [Fact(DisplayName = "AddAsync returns ConflictObjectResult if service throws UniqueObjectException")]
    [Trait("Category", "CountryControllerTests")]
    public async Task AddAsync_UniqueObject_ConflictObjectResult()
    {
        _mockCountryService.SetupAddAsyncThrowsUniqueObjectException();

        var countryRequest = new CountryRequest("Italy", "IT");

        var response = Assert.IsType<ConflictObjectResult>(await _countryController.AddAsync(countryRequest));
        Assert.Equal(StatusCodes.Status409Conflict, response.StatusCode);
    }

    [Fact(DisplayName = "AddAsync returns BadRequestObjectResult if service throws BadRequestException")]
    [Trait("Category", "CountryControllerTests")]
    public async Task AddAsync_BadRequest_BadRequestObjectResult()
    {
        _mockCountryService.SetupAddAsyncThrowsBadRequestException();

        var countryRequest = new CountryRequest("Italy", "IT");

        var response = Assert.IsType<BadRequestObjectResult>(await _countryController.AddAsync(countryRequest));
        Assert.Equal(StatusCodes.Status400BadRequest, response.StatusCode);
    }
}
