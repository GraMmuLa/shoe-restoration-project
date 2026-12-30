using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Features.Conditions.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockConditionService : IMockServiceSetup<ConditionResponse>
{
    private readonly Mock<IConditionService> _mockConditionService;

    public IConditionService Object => _mockConditionService.Object;

    public MockConditionService()
    {
        _mockConditionService = new Mock<IConditionService>();
    }

    public void SetupGetAllAsync(IList<ConditionResponse> response)
    {
        _mockConditionService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockConditionService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(ConditionResponse conditionResponse)
    {
        _mockConditionService.Setup(service => service.GetByIdAsync(conditionResponse.Id))
            .ReturnsAsync(conditionResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockConditionService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(ConditionResponse conditionResponse)
    {
        _mockConditionService.Setup(service => service.AddAsync(It.IsAny<ConditionRequest>()))
            .ReturnsAsync(conditionResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockConditionService.Setup(service => service.AddAsync(It.IsAny<ConditionRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockConditionService.Setup(service => service.AddAsync(It.IsAny<ConditionRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(ConditionResponse conditionResponse)
    {
        _mockConditionService.Setup(service => service.DeleteAsync(conditionResponse.Id))
            .ReturnsAsync(conditionResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockConditionService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(ConditionResponse conditionResponse)
    {
        _mockConditionService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ConditionRequest>()))
            .ReturnsAsync(conditionResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockConditionService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ConditionRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockConditionService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<ConditionRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}