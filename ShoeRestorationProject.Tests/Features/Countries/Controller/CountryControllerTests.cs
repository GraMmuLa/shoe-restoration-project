using Microsoft.Extensions.Logging;
using Moq;
using Serilog;
using ShoeRestorationProject.Features.Colors;
using ShoeRestorationProject.Features.Countries;
using ShoeRestorationProject.Tests.Abstraction.Controller;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Features.Countries.Controller;

public partial class CountryControllerTests : IBaseControllerTests
{
    private readonly MockCountryService _mockCountryService;
    private readonly CountryController _countryController;

    public CountryControllerTests()
    {
        _mockCountryService = new MockCountryService();
        var logger = new Mock<ILogger<CountryController>>();
        _countryController = new CountryController(_mockCountryService.Object, logger.Object);
    }
}
