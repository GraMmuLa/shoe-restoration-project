using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Roles.Service;

public partial class RolesServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns RoleResponse if id is valid")]
    [Trait("Category", "RolesService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var role = CreateTestRole();
        
        var roleId = role.Id;
        var roleRequest = _mapper.Map<RoleRequest>(role);
        
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        _mockRoleRepository.SetupGetWhenAsync(role);
        _mockRoleRepository.SetupUpdate(role);
        
        var actualResult = await _rolesService.UpdateAsync(roleId, roleRequest);
        var expectedResult = new RoleResponse(roleId, roleRequest.Name);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "RolesService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
        var role = CreateTestRole();

        var roleId = role.Id + 1;
        var roleRequest = _mapper.Map<RoleRequest>(role);
        
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        _mockRoleRepository.SetupGetWhenAsync((Role?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _rolesService.UpdateAsync(roleId, roleRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if role name already exists in other role")]
    [Trait("Category", "RolesService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var role1 = CreateTestRole();
        var role2 = new Role
        {
            Id = 2,
            Name = "Role2"
        };
        
        var role1Id = role1.Id;
        var roleRequest = new RoleRequest("Role2");

        _mockRoleRepository.SetupGetWhenAsync(role1);
        _mockRoleRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _rolesService.UpdateAsync(role1Id, roleRequest));
    }

}