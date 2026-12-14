using Microsoft.Extensions.Logging;
using Moq;
using Serilog;
using ShoeRestorationProject.Features.Colors;
using ShoeRestorationProject.Tests.Abstraction.Controller;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Features.Colors.Controller;

public partial class ColorControllerTests : IBaseControllerTests
{
    private readonly MockColorService _mockColorService;
    private readonly ColorController _colorController;

    public ColorControllerTests()
    {
        _mockColorService = new MockColorService();
        var logger = new Mock<ILogger<ColorController>>();
        _colorController = new ColorController(_mockColorService.Object, logger.Object);
    }
}
