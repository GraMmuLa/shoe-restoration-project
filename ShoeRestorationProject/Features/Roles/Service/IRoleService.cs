using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Roles.DTO;

namespace ShoeRestorationProject.Features.Roles.Service;

public interface IRoleService : ICrudService<RoleRequest, RoleResponse, int>
{
}
