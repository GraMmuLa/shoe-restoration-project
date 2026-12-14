using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync returns correct CountryResponse if id is valid")]
    [Trait("Category", "CountryService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var country = CreateCountry();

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
