using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Features.SkinTypes.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockSkinTypeService : IMockServiceSetup<SkinTypeResponse>
{
    private readonly Mock<ISkinTypeService> _mockSkinTypeService;

    public ISkinTypeService Object => _mockSkinTypeService.Object;

    public MockSkinTypeService()
    {
        _mockSkinTypeService = new Mock<ISkinTypeService>();
    }

    public void SetupGetAllAsync(IList<SkinTypeResponse> response)
    {
        _mockSkinTypeService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockSkinTypeService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(SkinTypeResponse skinTypeResponse)
    {
        _mockSkinTypeService.Setup(service => service.GetByIdAsync(skinTypeResponse.Id))
            .ReturnsAsync(skinTypeResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockSkinTypeService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(SkinTypeResponse skinTypeResponse)
    {
        _mockSkinTypeService.Setup(service => service.AddAsync(It.IsAny<SkinTypeRequest>()))
            .ReturnsAsync(skinTypeResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockSkinTypeService.Setup(service => service.AddAsync(It.IsAny<SkinTypeRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockSkinTypeService.Setup(service => service.AddAsync(It.IsAny<SkinTypeRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(SkinTypeResponse skinTypeResponse)
    {
        _mockSkinTypeService.Setup(service => service.DeleteAsync(skinTypeResponse.Id))
            .ReturnsAsync(skinTypeResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockSkinTypeService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(SkinTypeResponse skinTypeResponse)
    {
        _mockSkinTypeService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<SkinTypeRequest>()))
            .ReturnsAsync(skinTypeResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockSkinTypeService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<SkinTypeRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockSkinTypeService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<SkinTypeRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}