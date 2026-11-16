using Azure.Identity;
using ShoeRestorationProject.Features.Roles;

namespace ShoeRestorationProject.Features.Users.DTO;

public record UserResponse(int Id, string Username, string Email, RoleResponse RoleResponse);