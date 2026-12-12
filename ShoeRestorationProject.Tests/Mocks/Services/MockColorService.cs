using Microsoft.AspNetCore.Http.HttpResults;
using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Features.Colors.Service;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Helpers.Abstractions;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockColorService : IMockServiceSetup<ColorResponse>
{
    public Mock<IColorService> Mock {get; set;}
    
    public IColorService Object => Mock.Object;

    public MockColorService()
    {
        Mock = new Mock<IColorService>();
    }

    public void SetupGetAllAsync(IList<ColorResponse> response)
    {
        Mock
            .Setup(service=>service.GetAllAsync())
            .ReturnsAsync(response);
    }

    public void SetupGetAllAsyncThrowsException()
    {
        Mock
            .Setup(service => service.GetAllAsync())
            .ThrowsAsync(new Exception("Test Exception"));
    }

    public void SetupGetByIdAsync(ColorResponse response)
    {
        Mock
            .Setup(service => service
                .GetByIdAsync(It.IsAny<int>()))
            .ReturnsAsync(response);
        
    }

    public void SetupGetByIdAsyncThrowsNotFoundException()
    {
        Mock
            .Setup(service => service
                .GetByIdAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException());
    }

    public void SetupAddAsync(ColorResponse response)
    {
        Mock
            .Setup(service => service
                .AddAsync(It.IsAny<ColorRequest>()))
            .ReturnsAsync(response);
    }

    public void SetupAddAsyncThrowsUniqueObjectException()
    {
        Mock
            .Setup(service => service
                .AddAsync(It.IsAny<ColorRequest>()))
            .ThrowsAsync(new UniqueObjectException());
    }

        public void SetupAddAsyncThrowsBadRequestException()
        {
            Mock
            .Setup(service => service
                .AddAsync(It.IsAny<ColorRequest>()))
            .ThrowsAsync(new BadRequestException());
        }

    public void SetupDeleteAsync(ColorResponse response)
    {
        Mock
            .Setup(service => service
                .DeleteAsync(It.IsAny<int>()))
            .ReturnsAsync(response);
    }

    public void SetupDeleteAsyncThrowsNotFoundException()
    {
        Mock
            .Setup(service => service
                .DeleteAsync(It.IsAny<int>()))
            .ThrowsAsync(new NotFoundException());
    }

    public void SetupUpdateAsync(ColorResponse response)
    {
        Mock
            .Setup(service => service
                .UpdateAsync(It.IsAny<int>(), It.IsAny<ColorRequest>()))
            .ReturnsAsync(response);
    }

    public void SetupUpdateAsyncThrowsNotFoundException()
    {
        Mock
            .Setup(service => service
                .UpdateAsync(It.IsAny<int>(), It.IsAny<ColorRequest>()))
            .ThrowsAsync(new NotFoundException());
    }

    public void SetupUpdateAsyncThrowsUniqueObjectException()
    {
        Mock
            .Setup(service => service
                .UpdateAsync(It.IsAny<int>(), It.IsAny<ColorRequest>()))
            .ThrowsAsync(new UniqueObjectException());
    }
}
