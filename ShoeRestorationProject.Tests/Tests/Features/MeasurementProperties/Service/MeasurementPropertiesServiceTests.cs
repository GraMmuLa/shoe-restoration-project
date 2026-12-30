using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.MeasurementProperties.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.MeasurementProperties.Service;

public partial class MeasurementPropertiesServiceTests : IBaseServiceTests
{
    private readonly MockRepository<MeasurementProperty, int> _mockMeasurementPropertyRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly MeasurementPropertyService _measurementPropertiesService;

    public MeasurementPropertiesServiceTests()
    {
        _mockMeasurementPropertyRepository = new MockRepository<MeasurementProperty, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _measurementPropertiesService = new MeasurementPropertyService(_mockMeasurementPropertyRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static MeasurementProperty CreateTestMeasurementProperty()
    {
        return new MeasurementProperty
        {
            Id = 1,
            Name = "TestProperty"
        };
    }
}