using ShoeRestorationProject.Features.Roles.DTO;

namespace ShoeRestorationProject.Features.Users.DTO;

public record UserResponse(int Id, string Username, string Email, RoleResponse RoleResponse);