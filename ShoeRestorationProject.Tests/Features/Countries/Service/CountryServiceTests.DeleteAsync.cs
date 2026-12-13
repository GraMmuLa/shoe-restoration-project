using System;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests
{
    [Fact(DisplayName = "DeleteAsync returns CountryResponse if object was deleted successfully")]
    [Trait("Category", "CountryService Tests")]
    public async Task DeleteAsync_Success_CountryResponse()
    {
        var country = new Country
        {
            Id = 1,
            Name = "Italy",
            IsoCode = "IT"
        };

        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockCountryRepository.SetupDelete(country);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var expectedResult = _mapper.Map<CountryResponse>(country);
        var actualResult = await _countryService.DeleteAsync(country.Id);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync throws NotFoundException if object was not found")]
    [Trait("Category", "CountryService Tests")]
    public async Task DeleteAsync_NotFound_NotFoundException()
    {
        _mockCountryRepository.SetupExistsWhenAsync(false);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var invalidId = 2;

        await Assert.ThrowsAsync<NotFoundException>(() => _countryService.DeleteAsync(invalidId));
    }
}
