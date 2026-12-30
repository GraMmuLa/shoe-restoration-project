using MapsterMapper;
using ShoeRestorationProject.Tests.Mocks;
using ShoeRestorationProject.Tests.Mocks.Repositories;
using ShoeRestorationProject.Tests.Helpers.TestMapper;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Roles.Service;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Roles.Service;

public partial class RolesServiceTests : IBaseServiceTests
{
    private readonly MockRepository<Role, int> _mockRoleRepository;
    private readonly MockUnitOfWork _mockUnitOfWork;
    private readonly IMapper _mapper;
    private readonly RoleService _rolesService;

    public RolesServiceTests()
    {
        _mockRoleRepository = new MockRepository<Role, int>();
        _mockUnitOfWork = new MockUnitOfWork();
        _mapper = TestMapper.CreateMapper();

        _rolesService = new RoleService(_mockUnitOfWork.Object,
            _mockRoleRepository.Object, _mapper);
    }

    private static Role CreateTestRole()
    {
        return new Role
        {
            Id = 1,
            Name = "TestRole"
        };
    }
}