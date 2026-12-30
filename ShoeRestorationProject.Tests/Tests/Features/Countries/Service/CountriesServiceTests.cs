using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountriesServiceTests : IBaseServiceTests
{
    private readonly MockRepository<Country, int> _mockCountryRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly CountryService _countriesService;

    public CountriesServiceTests()
    {
        _mockCountryRepository = new MockRepository<Country, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _countriesService = new CountryService(_mockCountryRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static Country CreateTestCountry()
    {
        return new Country
        {
            Id = 1,
            Name = "TestCountry",
            IsoCode = "TC"
        };
    }
}