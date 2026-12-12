using System;
using ShoeRestorationProject.Features.Roles.DTO;

namespace ShoeRestorationProject.Features.Roles.Service;

public interface IRoleService
{
    public Task<RoleResponse> AddAsync(RoleRequest requestObject);
    public Task<RoleResponse> UpdateAsync(int id, RoleRequest requestObject);
    public Task<RoleResponse> DeleteAsync(int id);
    public Task<RoleResponse> GetByIdAsync(int id);
    public Task<IList<RoleResponse>> GetAllAsync();
}
