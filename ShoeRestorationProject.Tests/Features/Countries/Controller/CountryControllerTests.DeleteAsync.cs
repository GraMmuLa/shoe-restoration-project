using System;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Countries.Controller;

public partial class CountryControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "DeleteAsync returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "CountryController Tests")]
    public async Task DeleteAsync_Success_OkObjectResult()
    {
        var countryResponse = new CountryResponse(1, "Italy", "IT");

        _mockCountryService.SetupDeleteAsync(countryResponse);

        var response = Assert.IsType<OkObjectResult>(await _countryController.DeleteAsync(countryResponse.Id));
        var actualResult = response.Value;

        Assert.Equal(countryResponse, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync returns NotFoundObjectResult if object was not found")]
    [Trait("Category", "CountryController Tests")]
    public async Task DeleteAsync_NotFound_NotFoundObjectResult()
    {
        _mockCountryService.SetupDeleteAsyncThrowsNotFoundException();

        var invalidId = 1;
        var response = Assert.IsType<NotFoundObjectResult>(
            await _countryController.DeleteAsync(invalidId));
        
        Assert.Equal(StatusCodes.Status404NotFound, response.StatusCode);
    }
}
