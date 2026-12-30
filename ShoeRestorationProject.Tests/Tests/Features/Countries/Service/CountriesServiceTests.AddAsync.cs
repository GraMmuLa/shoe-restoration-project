using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountriesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns CountryResponse if Country doesn't exist")]
    [Trait("Category", "CountriesService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var country = CreateTestCountry();
        var countryRequest = _mapper.Map<CountryRequest>(country);

        _mockUnitOfWork.SetupExecuteAsync<Country>();
        
        _mockCountryRepository.SetupAddAsync(country);
        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockCountryRepository.SetupExistsWhenAsync(false);

        var actualResult = await _countriesService.AddAsync(countryRequest);
        var expectedResult = _mapper.Map<CountryResponse>(country);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if Country already exists")]
    [Trait("Category", "CountriesService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var country = CreateTestCountry();
        var countryRequest = _mapper.Map<CountryRequest>(country);

        _mockUnitOfWork.SetupExecuteAsync<Country>();
        _mockCountryRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _countriesService.AddAsync(countryRequest));
    }
}