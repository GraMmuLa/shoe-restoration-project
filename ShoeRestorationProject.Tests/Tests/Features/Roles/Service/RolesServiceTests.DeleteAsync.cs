using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Roles.Service;

public partial class RolesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns RoleResponse if roleId is valid")]
    [Trait("Category", "RolesService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var role = CreateTestRole();

        _mockUnitOfWork.SetupExecuteAsync<Role>();
        
        _mockRoleRepository.SetupGetWhenAsync(role);
        _mockRoleRepository.SetupDelete(role);
        
        var actualResult = await _rolesService.DeleteAsync(role.Id);
        var expectedResult = _mapper.Map<RoleResponse>(role);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if roleId is invalid")]
    [Trait("Category", "RolesService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var role = CreateTestRole();
        
        var roleId = role.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        _mockRoleRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _rolesService.DeleteAsync(roleId));
    }
}