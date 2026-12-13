using System;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests
{
    [Fact(DisplayName = "AddAsync returns CountryResponse if object was added successfully")]
    [Trait("Category", "CountryService Tests")]
    public async Task AddAsync_Success_CountryResponse()
    {
        var country = new Country
        {
            Id = 1,
            Name = "Italy",
            IsoCode = "IT"
        };

        _mockCountryRepository.SetupAddAsync(country);
        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var countryRequest = _mapper.Map<CountryRequest>(country);

        var expectedResult = _mapper.Map<CountryResponse>(country);
        var actualResult = await _countryService.AddAsync(countryRequest);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "AddAsync throws UniqueObjectException if object already exists")]
    [Trait("Category", "CountryService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        _mockCountryRepository.SetupExistsWhenAsync(true);
        _mockUnitOfWork.SetupExecute<Country>();

        var countryRequest = new CountryRequest("Italy", "IT");

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _countryService.AddAsync(countryRequest));
    }
}
