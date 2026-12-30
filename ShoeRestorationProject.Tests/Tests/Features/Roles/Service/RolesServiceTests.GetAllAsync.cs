using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Roles.Service;

public partial class RolesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<RoleResponse> with data")]
    [Trait("Category", "RolesService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<Role> roles = new List<Role>()
        {
            new() { Id = 1, Name = "Role1" },
            new() { Id = 2, Name = "Role2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        
        _mockRoleRepository.SetupGetAllAsync(roles);
        
        var actualResult = await _rolesService.GetAllAsync();
        var expectedResult = roles.Select(role=>_mapper.Map<RoleResponse>(role)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<RoleResponse>")]
    [Trait("Category", "RolesService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<Role> roles = new List<Role>();
        
        _mockUnitOfWork.SetupExecuteAsync<Role>();
        
        _mockRoleRepository.SetupGetAllAsync(roles);
        

        var actualResult = await _rolesService.GetAllAsync();
        var expectedResult = roles.Select(role=>_mapper.Map<RoleResponse>(role)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}