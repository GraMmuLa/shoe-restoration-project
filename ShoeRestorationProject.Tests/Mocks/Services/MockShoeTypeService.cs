using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Features.ShoeTypes.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockShoeTypeService : IMockServiceSetup<ShoeTypeResponse>
{
    private readonly Mock<IShoeTypeService> _mockShoeTypeService;

    public IShoeTypeService Object => _mockShoeTypeService.Object;

    public MockShoeTypeService()
    {
        _mockShoeTypeService = new Mock<IShoeTypeService>();
    }

    public void SetupGetAllAsync(IList<ShoeTypeResponse> response)
    {
        _mockShoeTypeService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockShoeTypeService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(ShoeTypeResponse shoeTypeResponse)
    {
        _mockShoeTypeService.Setup(service => service.GetByIdAsync(shoeTypeResponse.Id))
            .ReturnsAsync(shoeTypeResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockShoeTypeService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(ShoeTypeResponse shoeTypeResponse)
    {
        _mockShoeTypeService.Setup(service => service.AddAsync(It.IsAny<ShoeTypeRequest>()))
            .ReturnsAsync(shoeTypeResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockShoeTypeService.Setup(service => service.AddAsync(It.IsAny<ShoeTypeRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockShoeTypeService.Setup(service => service.AddAsync(It.IsAny<ShoeTypeRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(ShoeTypeResponse shoeTypeResponse)
    {
        _mockShoeTypeService.Setup(service => service.DeleteAsync(shoeTypeResponse.Id))
            .ReturnsAsync(shoeTypeResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockShoeTypeService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(ShoeTypeResponse shoeTypeResponse)
    {
        _mockShoeTypeService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ShoeTypeRequest>()))
            .ReturnsAsync(shoeTypeResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockShoeTypeService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ShoeTypeRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockShoeTypeService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ShoeTypeRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}