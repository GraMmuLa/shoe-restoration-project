using System;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync returns CountryResponse if object was deleted successfully")]
    [Trait("Category", "CountryService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var country = CreateCountry();

        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockCountryRepository.SetupDelete(country);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var expectedResult = _mapper.Map<CountryResponse>(country);
        var actualResult = await _countryService.DeleteAsync(country.Id);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync throws NotFoundException if object was not found")]
    [Trait("Category", "CountryService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        _mockCountryRepository.SetupExistsWhenAsync(false);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var invalidId = 2;

        await Assert.ThrowsAsync<NotFoundException>(() => _countryService.DeleteAsync(invalidId));
    }
}
