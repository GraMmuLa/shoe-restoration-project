using Moq;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.Service;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Helpers.Abstractions;
using ShoeRestorationProject.Common.Exceptions;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockCountryService : IMockServiceSetup<CountryResponse>
{
    private readonly Mock<ICountryService> _mockCountryService;
    
    public ICountryService Object => _mockCountryService.Object;

    public MockCountryService()
    {
        _mockCountryService = new Mock<ICountryService>();
    }
    
    public void SetupGetAllAsync(IList<CountryResponse> countries)
    {
        _mockCountryService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(countries);
    }
    
    public void SetupGetAllAsyncThrowsException()
    {
        _mockCountryService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(CountryResponse countryResponse)
    {
        _mockCountryService.Setup(service => service.GetByIdAsync(countryResponse.Id))
            .ReturnsAsync(countryResponse);
    }
    
    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockCountryService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(CountryResponse countryResponse)
    {
        _mockCountryService.Setup(service => service.AddAsync(It.IsAny<CountryRequest>()))
            .ReturnsAsync(countryResponse);
    }
    
    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockCountryService.Setup(service => service.AddAsync(It.IsAny<CountryRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

        public void SetupAddAsyncThrowsBadRequestException()
        {
            _mockCountryService.Setup(service => service
                .DeleteAsync(It.IsAny<CountryRequest>()))
                .ThrowsAsync(new BadRequestException());
        }

    public void SetupDeleteAsync(CountryResponse countryResponse)
    {
        _mockCountryService.Setup(service => service.DeleteAsync(countryResponse.Id))
            .ReturnsAsync(countryResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockCountryService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(CountryResponse countryResponse)
    {
        _mockCountryService.Setup(service => service.UpdateAsync(It.IsAny<int>(),
                It.IsAny<CountryRequest>()))
            .ReturnsAsync(countryResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockCountryService.Setup(service => service
            .UpdateAsync(It.IsAny<int>(),It.IsAny<CountryRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockCountryService.Setup(service => service
            .UpdateAsync(It.IsAny<int>(),It.IsAny<CountryRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}