using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SkinTypes.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SkinTypes.Service;

public partial class SkinTypesServiceTests : IBaseServiceTests
{
    private readonly MockRepository<SkinType, int> _mockSkinTypeRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly SkinTypeService _skinTypesService;

    public SkinTypesServiceTests()
    {
        _mockSkinTypeRepository = new MockRepository<SkinType, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _skinTypesService = new SkinTypeService(_mockSkinTypeRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static SkinType CreateTestSkinType()
    {
        return new SkinType
        {
            Id = 1,
            Name = "TestSkinType"
        };
    }
}