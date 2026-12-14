using MapsterMapper;
using Moq;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Countries.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;

namespace ShoeRestorationProject.Tests.Features.Countries.Service;

public partial class CountryServiceTests : IBaseServiceTests
{
    private readonly MockRepository<Country, int> _mockCountryRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly ICountryService _countryService;

    public CountryServiceTests()
    {
        _mockCountryRepository = new MockRepository<Country, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();
        _countryService = new CountryService(_mockCountryRepository.Object,
            _mockUnitOfWork.Object, _mapper);
    }
    
    private Country CreateCountry()
    {
        return new Country
        {
            Id = 1,
            Name = "Italy",
            IsoCode = "IT"
        };
    }
}