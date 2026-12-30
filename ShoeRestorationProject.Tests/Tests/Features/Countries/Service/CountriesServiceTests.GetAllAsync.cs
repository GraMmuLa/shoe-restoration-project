using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountriesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<CountryResponse> with data")]
    [Trait("Category", "CountriesService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<Country> countries = new List<Country>()
        {
            new() { Id = 1, Name = "Country1" },
            new() { Id = 2, Name = "Country2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        
        _mockCountryRepository.SetupGetAllAsync(countries);
        
        var actualResult = await _countriesService.GetAllAsync();
        var expectedResult = countries.Select(country=>_mapper.Map<CountryResponse>(country)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<CountryResponse>")]
    [Trait("Category", "CountriesService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<Country> countries = new List<Country>();
        
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        
        _mockCountryRepository.SetupGetAllAsync(countries);
        

        var actualResult = await _countriesService.GetAllAsync();
        var expectedResult = countries.Select(country=>_mapper.Map<CountryResponse>(country)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}