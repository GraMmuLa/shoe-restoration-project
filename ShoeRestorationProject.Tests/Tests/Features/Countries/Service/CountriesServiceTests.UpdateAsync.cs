using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountriesServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns CountryResponse if id is valid")]
    [Trait("Category", "CountriesService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var country = CreateTestCountry();
        
        var countryId = country.Id;
        var countryRequest = _mapper.Map<CountryRequest>(country);
        
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockCountryRepository.SetupUpdate(country);
        
        var actualResult = await _countriesService.UpdateAsync(countryId, countryRequest);
        var expectedResult = _mapper.Map<CountryResponse>(country);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "CountriesService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var country = CreateTestCountry();

        var countryId = country.Id + 1;
        var countryRequest = _mapper.Map<CountryRequest>(country);
        
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        _mockCountryRepository.SetupGetWhenAsync((Country?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _countriesService.UpdateAsync(countryId, countryRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other country")]
    [Trait("Category", "CountriesService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var country1 = CreateTestCountry();
        var country2 = new Country
        {
            Id = 2,
            Name = "Country2",
            IsoCode = "TC2"
        };
        
        var country1Id = country1.Id;
        var countryRequest = _mapper.Map<CountryRequest>(country2);

        _mockCountryRepository.SetupGetWhenAsync(country1);
        _mockCountryRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _countriesService.UpdateAsync(country1Id, countryRequest));
    }

}