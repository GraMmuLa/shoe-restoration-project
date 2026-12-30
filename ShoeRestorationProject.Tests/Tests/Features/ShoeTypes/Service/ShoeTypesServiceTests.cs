using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.ShoeTypes.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.ShoeTypes.Service;

public partial class ShoeTypesServiceTests : IBaseServiceTests
{
    private readonly MockRepository<ShoeType, int> _mockShoeTypeRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly ShoeTypeService _shoeTypesService;

    public ShoeTypesServiceTests()
    {
        _mockShoeTypeRepository = new MockRepository<ShoeType, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _shoeTypesService = new ShoeTypeService(_mockShoeTypeRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static ShoeType CreateTestShoeType()
    {
        return new ShoeType
        {
            Id = 1,
            Name = "TestShoeType"
        };
    }
}