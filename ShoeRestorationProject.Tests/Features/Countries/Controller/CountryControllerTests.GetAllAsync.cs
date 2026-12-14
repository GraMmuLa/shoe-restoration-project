using System.Drawing;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;

namespace ShoeRestorationProject.Tests.Features.Countries.Controller;

public partial class CountryControllerTests : IBaseControllerTests
{
    [Fact(DisplayName = "GetAllAsync returns OkObjectResult and correct list if list is not empty")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetAllAsync_NotEmptyList_OkObjectResult()
    {
        var colorResponses = new List<CountryResponse>
        {
            new CountryResponse(1, "Italy", "IT"),
            new CountryResponse(2, "Germany", "DE")
        };

        _mockCountryService.SetupGetAllAsync(colorResponses);

        var response = Assert.IsType<OkObjectResult>((await _countryController.GetAllAsync()).Result);
        var actualResult = Assert.IsType<IList<CountryResponse>>(response.Value, exactMatch: false);

        Assert.Equal(colorResponses, actualResult);
    }

    [Fact(DisplayName = "GetAllAsync returns NoContentResult if list is empty")]
    [Trait("Category", "CountryController Tests")]
    public async Task GetAllAsync_EmptyList_NoContentResult()
    {

        _mockCountryService.SetupGetAllAsync(new List<CountryResponse>());

        var response = Assert.IsType<NoContentResult>((await _countryController.GetAllAsync()).Result);

        Assert.Equal(StatusCodes.Status204NoContent, response.StatusCode);
    }
}
