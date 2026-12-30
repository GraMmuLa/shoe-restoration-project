using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Features.SizeMetrics.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockSizeMetricService : IMockServiceSetup<SizeMetricResponse>
{
    private readonly Mock<ISizeMetricService> _mockSizeMetricService;

    public ISizeMetricService Object => _mockSizeMetricService.Object;

    public MockSizeMetricService()
    {
        _mockSizeMetricService = new Mock<ISizeMetricService>();
    }

    public void SetupGetAllAsync(IList<SizeMetricResponse> response)
    {
        _mockSizeMetricService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockSizeMetricService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(SizeMetricResponse sizeMetricResponse)
    {
        _mockSizeMetricService.Setup(service => service.GetByIdAsync(sizeMetricResponse.Id))
            .ReturnsAsync(sizeMetricResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockSizeMetricService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(SizeMetricResponse sizeMetricResponse)
    {
        _mockSizeMetricService.Setup(service => service.AddAsync(It.IsAny<SizeMetricRequest>()))
            .ReturnsAsync(sizeMetricResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockSizeMetricService.Setup(service => service.AddAsync(It.IsAny<SizeMetricRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockSizeMetricService.Setup(service => service.AddAsync(It.IsAny<SizeMetricRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(SizeMetricResponse sizeMetricResponse)
    {
        _mockSizeMetricService.Setup(service => service.DeleteAsync(sizeMetricResponse.Id))
            .ReturnsAsync(sizeMetricResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockSizeMetricService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(SizeMetricResponse sizeMetricResponse)
    {
        _mockSizeMetricService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<SizeMetricRequest>()))
            .ReturnsAsync(sizeMetricResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockSizeMetricService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<SizeMetricRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockSizeMetricService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<SizeMetricRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}