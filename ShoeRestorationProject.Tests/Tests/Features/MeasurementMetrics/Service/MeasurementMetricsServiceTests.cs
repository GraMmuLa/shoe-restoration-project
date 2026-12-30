using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementMetrics.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementMetrics.Service;

public partial class MeasurementMetricsServiceTests : IBaseServiceTests
{
    private readonly MockRepository<MeasurementMetric, int> _mockMeasurementMetricRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly MeasurementMetricService _measurementMetricsService;

    public MeasurementMetricsServiceTests()
    {
        _mockMeasurementMetricRepository = new MockRepository<MeasurementMetric, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _measurementMetricsService = new MeasurementMetricService(_mockMeasurementMetricRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static MeasurementMetric CreateTestMeasurementMetric()
    {
        return new MeasurementMetric
        {
            Id = 1,
            Name = "TestMetric",
        };
    }
}