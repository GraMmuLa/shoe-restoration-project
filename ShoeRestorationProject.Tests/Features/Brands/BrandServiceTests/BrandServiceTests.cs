using MapsterMapper;
using ShoeRestorationProject.Models;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandService;

public partial class BrandServiceTests
{
    private readonly MockBrandRepository _mockBrandRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly ShoeRestorationProject.Features.Brands.BrandService _brandService;

    public BrandServiceTests()
    {
        _mockBrandRepository = new MockBrandRepository();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.TestMapper.CreateMapper();
        _brandService = new ShoeRestorationProject.Features.Brands.BrandService(_mockBrandRepository.Object,
            _mockUnitOfWork.Object, _mapper);
    }

    private Brand CreateTestBrand()
    {
        return new Brand
        {
            Id = 1,
            Name = "TestBrand",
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