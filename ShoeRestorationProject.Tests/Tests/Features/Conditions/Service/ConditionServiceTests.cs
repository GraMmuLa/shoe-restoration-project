using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Conditions.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Conditions.Service;

public partial class ConditionServiceTests : IBaseServiceTests
{
    private readonly MockRepository<Condition, int> _mockConditionRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly ConditionService _conditionService;

    public ConditionServiceTests()
    {
        _mockConditionRepository = new MockRepository<Condition, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _conditionService = new ConditionService(_mockConditionRepository.Object,
            _mockUnitOfWork.Object,
            _mapper);
    }

    private static Condition CreateTestCondition()
    {
        return new Condition
        {
            Id = 1,
            Name = "TestCondition",
        };
    }
}