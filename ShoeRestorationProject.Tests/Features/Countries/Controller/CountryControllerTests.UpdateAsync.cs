using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;
using Xunit.Sdk;

namespace ShoeRestorationProject.Tests.Features.Countries.Controller;

public partial class CountryControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "UpdateAsync returns OkObjectResult if object was updated successfully")]
    [Trait("Category", "CountryController Tests")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var countryResponse = new CountryResponse(1, "Italy", "IT");

        _mockCountryService.SetupUpdateAsync(countryResponse);

        var _countryRequest = new CountryRequest(countryResponse.Name, countryResponse.IsoCode);
        var response = Assert.IsType<OkObjectResult>(
            await _countryController.UpdateAsync(countryResponse.Id, _countryRequest));

        var actualResult = response.Value;
        Assert.Equal(countryResponse, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync returns NotFoundObjectResult if object was not found")]
    [Trait("Category", "CountryController Tests")]
    public async Task UpdateAsync_NotFound_NotFoundObjectResult()
    {
        _mockCountryService.SetupUpdateAsyncThrowsNotFoundException();

        var _countryRequest = new CountryRequest("Italy", "IT");
        var invalidId = 2;

        var response = Assert.IsType<NotFoundObjectResult>(
            await _countryController.UpdateAsync(invalidId, _countryRequest));

        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
    }

    [Fact(DisplayName = "UpdateAsync returns ConflictObjectResult if service throws UniqueObjectException")]
    [Trait("Category", "CountryController Tests")]
    public async Task UpdateAsync_NameAlreadyExists_ConflictObjectResult()
    {
        _mockCountryService.SetupUpdateAsyncThrowsUniqueObjectException();

        var _countryRequest = new CountryRequest("Italy", "IT");
        var invalidId = 2;

        var response = Assert.IsType<ConflictObjectResult>(
            await _countryController.UpdateAsync(invalidId, _countryRequest));

        Assert.Equal(StatusCodes.Status409Conflict, response.StatusCode);
    }
}
