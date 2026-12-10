using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands;
using ShoeRestorationProject.Features.Brands.BrandService;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Tests.Helpers.Abstractions;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockBrandService : IMockServiceSetup<BrandResponse>
{
    private readonly Mock<IBrandService> _mockBrandService;
    
    public IBrandService Object => _mockBrandService.Object;

    public MockBrandService()
    {
        _mockBrandService = new Mock<IBrandService>();
    }

    public void SetupGetAllAsync(IList<BrandResponse> brands)
    {
        _mockBrandService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(brands);
    }
    
    public void SetupGetAllAsyncThrowsException()
    {
        _mockBrandService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(BrandResponse brandResponse)
    {
        _mockBrandService.Setup(service => service.GetByIdAsync(brandResponse.Id))
            .ReturnsAsync(brandResponse);
    }
    
    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockBrandService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(BrandResponse brandResponse)
    {
        _mockBrandService.Setup(service => service.AddAsync(It.IsAny<BrandRequest>()))
            .ReturnsAsync(brandResponse);
    }
    
    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockBrandService.Setup(service => service.AddAsync(It.IsAny<BrandRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
    
    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockBrandService.Setup(service => service.AddAsync(It.IsAny<BrandRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(BrandResponse brandResponse)
    {
        _mockBrandService.Setup(service => service.DeleteAsync(brandResponse.Id))
            .ReturnsAsync(brandResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockBrandService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(BrandResponse brandResponse)
    {
        _mockBrandService.Setup(service => service.UpdateAsync(It.IsAny<int>(),It.IsAny<BrandRequest>()))
            .ReturnsAsync(brandResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockBrandService.Setup(service => service
            .UpdateAsync(It.IsAny<int>(),It.IsAny<BrandRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockBrandService.Setup(service => service
            .UpdateAsync(It.IsAny<int>(),It.IsAny<BrandRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}