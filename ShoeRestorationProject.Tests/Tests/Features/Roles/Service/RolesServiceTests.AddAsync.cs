using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Roles.Service;

public partial class RolesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns RoleResponse if Role doesn't exist")]
    [Trait("Category", "RolesService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var role = CreateTestRole();
        var roleRequest = _mapper.Map<RoleRequest>(role);

        _mockUnitOfWork.SetupExecuteAsync<Role>();
        
        _mockRoleRepository.SetupAddAsync(role);
        _mockRoleRepository.SetupGetWhenAsync(role);
        _mockRoleRepository.SetupExistsWhenAsync(false);

        var actualResult = await _rolesService.AddAsync(roleRequest);
        var expectedResult = _mapper.Map<RoleResponse>(role);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if Role already exists")]
    [Trait("Category", "RolesService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var role = CreateTestRole();
        var roleRequest = _mapper.Map<RoleRequest>(role);

        _mockUnitOfWork.SetupExecuteAsync<Role>();
        _mockRoleRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _rolesService.AddAsync(roleRequest));
    }
}