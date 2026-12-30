using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Roles.Service;

public partial class RolesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns RoleResponse if id is valid")]
    [Trait("Category", "RolesService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var role = CreateTestRole();
        var expectedResult = _mapper.Map<RoleResponse>(role);
        
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        _mockRoleRepository.SetupGetWhenAsync(role);
        
        var actualResult = await _rolesService.GetByIdAsync(role.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "RolesService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        _mockRoleRepository.SetupGetWhenAsync((Role?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _rolesService.GetByIdAsync(requestId));
    }

}