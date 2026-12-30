using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Colors.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{
    private readonly MockRepository<Color, int> _mockColorRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly ColorService _colorService;

    public ColorServiceTests()
    {
        _mockColorRepository = new MockRepository<Color, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _colorService = new ColorService(_mockColorRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static Color CreateTestColor()
    {
        return new Color
        {
            Id = 1,
            Name = "TestColor",
        };
    }
}