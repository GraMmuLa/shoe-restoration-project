using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SizeMetrics.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SizeMetrics.Service;

public partial class SizeMetricsServiceTests : IBaseServiceTests
{
    private readonly MockRepository<SizeMetric, int> _mockSizeMetricRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly SizeMetricService _sizeMetricsService;

    public SizeMetricsServiceTests()
    {
        _mockSizeMetricRepository = new MockRepository<SizeMetric, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _sizeMetricsService = new SizeMetricService(_mockSizeMetricRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static SizeMetric CreateTestSizeMetric()
    {
        return new SizeMetric
        {
            Id = 1,
            Name = "TestSizeMetric"
        };
    }
}