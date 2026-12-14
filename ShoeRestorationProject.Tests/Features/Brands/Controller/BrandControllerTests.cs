using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Brands;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Tests.Abstraction.Controller;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Features.Brands.Controller;

public partial class BrandControllerTests : IBaseControllerTests
{
    private readonly MockBrandService _mockBrandService;
    private readonly BrandController _brandController;

    public BrandControllerTests()
    {
        _mockBrandService = new MockBrandService();
        var logger = new Mock<ILogger<BrandController>>();
        _brandController = new BrandController(_mockBrandService.Object,
            logger.Object);
    }

    private BrandResponse CreateTestBrandResponse()
    {
        return new BrandResponse(1, "TestBrand", "Test Description",
            new CountryResponse(1, "TestCountry", "TC"));
    }
}
