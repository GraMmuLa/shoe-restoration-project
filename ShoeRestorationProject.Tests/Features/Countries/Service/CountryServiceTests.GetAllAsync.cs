using System;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync returns IList<CountryResponse> if table is not empty")]
    [Trait("Category", "CountryService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        var countries = new List<Country>
        {
            CreateCountry(),
            new Country
            {
                Id = 2,
                Name = "Germany",
                IsoCode = "DE"
            }
        };
        _mockCountryRepository.SetupGetAllAsync(countries);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var expectedResult = countries
            .Select(x => _mapper.Map<CountryResponse>(x));
        var actualResult = await _countryService.GetAllAsync();


        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync returns empty IList<CountryResponse> if table is empty")]
    [Trait("Category", "CountryService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        _mockCountryRepository.SetupGetAllAsync(new List<Country>());

        _mockUnitOfWork.SetupExecuteAsync<Country>();

        Assert.Empty(await _countryService.GetAllAsync());
    }
}
