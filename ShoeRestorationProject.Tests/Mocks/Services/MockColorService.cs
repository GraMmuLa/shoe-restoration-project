using Moq;
using ShoeRestorationProject.Features.Colors.Service;

namespace ShoeRestorationProject.Tests.Mocks.Services;

public class MockColorService
{
    public Mock<IColorService> Mock {get; set;}
    
    public IColorService Object => Mock.Object;

    public MockColorService()
    {
        Mock = new Mock<IColorService>();
    }
}
