using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountriesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns CountryResponse if id is valid")]
    [Trait("Category", "CountriesService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var country = CreateTestCountry();
        var expectedResult = _mapper.Map<CountryResponse>(country);
        
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        _mockCountryRepository.SetupGetWhenAsync(country);
        
        var actualResult = await _countriesService.GetByIdAsync(country.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "CountriesService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<Country>();
        _mockCountryRepository.SetupGetWhenAsync((Country?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _countriesService.GetByIdAsync(requestId));
    }

}