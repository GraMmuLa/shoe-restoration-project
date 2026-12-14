using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Tests.Mocks.Services;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Brands.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Brands.Service;

public partial class BrandServiceTests : IBaseServiceTests
{
    private readonly MockRepository<Brand, int> _mockBrandRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly MockCountryService _mockCountryService;
    private readonly BrandService _brandService;

    public BrandServiceTests()
    {
        _mockBrandRepository = new MockRepository<Brand, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();
        _mockCountryService = new MockCountryService();

        _brandService = new BrandService(_mockBrandRepository.Object,
            _mockCountryService.Object, _mockUnitOfWork.Object,
            _mapper);
    }

    private static Brand CreateTestBrand()
    {
        return new Brand
        {
            Id = 1,
            Name = "TestBrand",
            Description = "TestDescription",
            CountryId = 1,
            Country = new Country
            {
                Id = 1,
                Name = "TestCountry",
                IsoCode = "TC"
            }
        };
    }
}
