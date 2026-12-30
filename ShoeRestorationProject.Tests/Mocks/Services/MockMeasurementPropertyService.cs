using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Features.MeasurementProperties.Service;
using ShoeRestorationProject.Tests.Abstraction.Mock;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockMeasurementPropertyService : IMockServiceSetup<MeasurementPropertyResponse>
{
    private readonly Mock<IMeasurementPropertyService> _mockMeasurementPropertyService;

    public IMeasurementPropertyService Object => _mockMeasurementPropertyService.Object;

    public MockMeasurementPropertyService()
    {
        _mockMeasurementPropertyService = new Mock<IMeasurementPropertyService>();
    }

    public void SetupGetAllAsync(IList<MeasurementPropertyResponse> response)
    {
        _mockMeasurementPropertyService.Setup(service => service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        _mockMeasurementPropertyService.Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(MeasurementPropertyResponse measurementPropertyResponse)
    {
        _mockMeasurementPropertyService.Setup(service => service.GetByIdAsync(measurementPropertyResponse.Id))
            .ReturnsAsync(measurementPropertyResponse);
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        _mockMeasurementPropertyService.Setup(service => service.GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupAddAsync(MeasurementPropertyResponse measurementPropertyResponse)
    {
        _mockMeasurementPropertyService.Setup(service => service.AddAsync(It.IsAny<MeasurementPropertyRequest>()))
            .ReturnsAsync(measurementPropertyResponse);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        _mockMeasurementPropertyService.Setup(service => service.AddAsync(It.IsAny<MeasurementPropertyRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }

    public void SetupAddAsyncThrowsBadRequestException()
    {
        _mockMeasurementPropertyService.Setup(service => service.AddAsync(It.IsAny<MeasurementPropertyRequest>()))
            .ThrowsAsync(new BadRequestException("Test Exception"));
    }

    public void SetupDeleteAsync(MeasurementPropertyResponse measurementPropertyResponse)
    {
        _mockMeasurementPropertyService.Setup(service => service.DeleteAsync(measurementPropertyResponse.Id))
            .ReturnsAsync(measurementPropertyResponse);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        _mockMeasurementPropertyService.Setup(service => service.DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsync(MeasurementPropertyResponse measurementPropertyResponse)
    {
        _mockMeasurementPropertyService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<MeasurementPropertyRequest>()))
            .ReturnsAsync(measurementPropertyResponse);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        _mockMeasurementPropertyService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<MeasurementPropertyRequest>()))
            .ThrowsAsync(new NotFoundException("Test Exception"));
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        _mockMeasurementPropertyService.Setup(service => service.UpdateAsync(It.IsAny<int>(), It.IsAny<MeasurementPropertyRequest>()))
            .ThrowsAsync(new UniqueObjectException("Test Exception"));
    }
}