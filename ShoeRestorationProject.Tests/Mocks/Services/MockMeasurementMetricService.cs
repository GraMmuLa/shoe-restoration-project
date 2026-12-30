using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Features.MeasurementMetrics.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockMeasurementMetricService : IMockServiceSetup<MeasurementMetricResponse>
{
    private readonly Mock<IMeasurementMetricService> _mockMeasurementMetricService;

    public IMeasurementMetricService Object => _mockMeasurementMetricService.Object;

    public MockMeasurementMetricService()
    {
        _mockMeasurementMetricService = new Mock<IMeasurementMetricService>();
    }

    public void SetupGetAllAsync(IList<MeasurementMetricResponse> response)
    {
        _mockMeasurementMetricService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockMeasurementMetricService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(MeasurementMetricResponse measurementMetricResponse)
    {
        _mockMeasurementMetricService.Setup(service => service.GetByIdAsync(measurementMetricResponse.Id))
            .ReturnsAsync(measurementMetricResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockMeasurementMetricService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(MeasurementMetricResponse measurementMetricResponse)
    {
        _mockMeasurementMetricService.Setup(service => service.AddAsync(It.IsAny<MeasurementMetricRequest>()))
            .ReturnsAsync(measurementMetricResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockMeasurementMetricService.Setup(service => service.AddAsync(It.IsAny<MeasurementMetricRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockMeasurementMetricService.Setup(service => service.AddAsync(It.IsAny<MeasurementMetricRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(MeasurementMetricResponse measurementMetricResponse)
    {
        _mockMeasurementMetricService.Setup(service => service.DeleteAsync(measurementMetricResponse.Id))
            .ReturnsAsync(measurementMetricResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockMeasurementMetricService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(MeasurementMetricResponse measurementMetricResponse)
    {
        _mockMeasurementMetricService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<MeasurementMetricRequest>()))
            .ReturnsAsync(measurementMetricResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockMeasurementMetricService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<MeasurementMetricRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockMeasurementMetricService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<MeasurementMetricRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}