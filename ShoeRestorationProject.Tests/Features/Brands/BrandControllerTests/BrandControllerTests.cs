using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandController;

public partial class BrandControllerTests
{
    private readonly MockBrandService _mockBrandService;
    private readonly ShoeRestorationProject.Features.Brands.BrandController _brandController;
    private readonly Mock<ILogger> _logger;

    public BrandControllerTests()
    {
        _mockBrandService = new MockBrandService();
        _logger = new Mock<ILogger>();
        _brandController = new ShoeRestorationProject.Features.Brands.BrandController(_mockBrandService.Object,
            _logger.Object);
    }
}