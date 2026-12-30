using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Features.Roles.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockRoleService : IMockServiceSetup<RoleResponse>
{
    private readonly Mock<IRoleService> _mockRoleService;

    public IRoleService Object => _mockRoleService.Object;

    public MockRoleService()
    {
        _mockRoleService = new Mock<IRoleService>();
    }

    public void SetupGetAllAsync(IList<RoleResponse> response)
    {
        _mockRoleService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockRoleService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(RoleResponse roleResponse)
    {
        _mockRoleService.Setup(service => service.GetByIdAsync(roleResponse.Id))
            .ReturnsAsync(roleResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockRoleService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(RoleResponse roleResponse)
    {
        _mockRoleService.Setup(service => service.AddAsync(It.IsAny<RoleRequest>()))
            .ReturnsAsync(roleResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockRoleService.Setup(service => service.AddAsync(It.IsAny<RoleRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockRoleService.Setup(service => service.AddAsync(It.IsAny<RoleRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(RoleResponse roleResponse)
    {
        _mockRoleService.Setup(service => service.DeleteAsync(roleResponse.Id))
            .ReturnsAsync(roleResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockRoleService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(RoleResponse roleResponse)
    {
        _mockRoleService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<RoleRequest>()))
            .ReturnsAsync(roleResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockRoleService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<RoleRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockRoleService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<RoleRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}