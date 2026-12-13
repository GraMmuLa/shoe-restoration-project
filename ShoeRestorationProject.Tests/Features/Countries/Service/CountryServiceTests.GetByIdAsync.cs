using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests
{
    [Fact(DisplayName = "GetByIdAsync returns correct CountryResponse if id is valid")]
    [Trait("Category", "CountryService Tests")]
    public async Task GetByIdAsync_ValidId_CountryResponse()
    {
        var country = new Country
        {
            Id = 1,
            Name = "Italy",
            IsoCode = "IT"
        };

        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var expectedResult = _mapper.Map<CountryResponse>(country);
        var actualResult = await _countryService.GetByIdAsync(country.Id);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "GetByIdAsync throws NotFoundException if id is invalid")]
    [Trait("Category", "CountryService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        _mockCountryRepository.SetupGetWhenAsync((Country?)null);
        _mockUnitOfWork.SetupExecuteAsync<Country>();

        var invalidId = 2;
        
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _countryService.GetByIdAsync(invalidId));
    }
}
