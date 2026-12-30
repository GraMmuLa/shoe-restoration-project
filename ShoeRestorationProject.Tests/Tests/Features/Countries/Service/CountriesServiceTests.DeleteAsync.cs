using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountriesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns CountryResponse if countryId is valid")]
    [Trait("Category", "CountriesService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var country = CreateTestCountry();

        _mockUnitOfWork.SetupExecuteAsync<Country>();
        
        _mockCountryRepository.SetupGetWhenAsync(country);
        _mockCountryRepository.SetupDelete(country);
        
        var actualResult = await _countriesService.DeleteAsync(country.Id);
        var expectedResult = _mapper.Map<CountryResponse>(country);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if countryId is invalid")]
    [Trait("Category", "CountriesService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var country = CreateTestCountry();
        
        var countryId = country.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        _mockCountryRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _countriesService.DeleteAsync(countryId));
    }
}