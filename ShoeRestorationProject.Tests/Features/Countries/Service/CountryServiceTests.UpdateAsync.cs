using System;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests
{
    [Fact(DisplayName = "UpdateAsync returns CountryResponse if object was updated successfully")]
    [Trait("Category", "CountryService Tests")]
    public async Task UpdateAsync_Success_CountryResponse()
    {
        var country = new Country
        {
            Id = 1,
            Name = "Italy",
            IsoCode = "IT"
        };

        _mockCountryRepository.SetupExistsWhenAsync(false);
        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockCountryRepository.SetupUpdate(country);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var countryRequest = _mapper.Map<CountryRequest>(country);
        
        var expectedResult = _mapper.Map<CountryResponse>(country);
        var actualResult = await _countryService.UpdateAsync(country.Id, countryRequest);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync throws NotFoundException if object was not found")]
    [Trait("Category", "CountryService Tests")]
    public async Task UpdateAsync_NotFound_NotFoundException()
    {
        _mockCountryRepository.SetupExistsWhenAsync(false);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var invalidId = 2;
        var countryRequest = new CountryRequest("Italy", "IT");

        await Assert.ThrowsAsync<NotFoundException>(async () =>
            await _countryService.UpdateAsync(invalidId, countryRequest));
    }

    [Fact(DisplayName = "UpdateAsync throws UniqueObjectException if another object with this name or isocode already exists")]
    [Trait("Category", "CountryService Tests")]
    public async Task UpdateAsync_AlreadyExistsWithName_UniqueObjectException()
    {
        _mockCountryRepository.SetupExistsWhenAsync(true);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var invalidId = 2;
        var countryRequest = new CountryRequest("Italy", "IT");

        await Assert.ThrowsAsync<UniqueObjectException>(async () =>
            await _countryService.UpdateAsync(invalidId, countryRequest));
    }
}
