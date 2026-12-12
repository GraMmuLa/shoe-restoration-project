using System;
using ShoeRestorationProject.Features.Users.DTO;

namespace ShoeRestorationProject.Features.Users.Service;

public interface IUserService
{
    // TODO
    // public Task<UserResponse> AddAsync(UserRequest requestObject);
    // public Task<UserResponse> UpdateAsync(int id, UserRequest requestObject);
    // public Task<UserResponse> DeleteAsync(int id);
    public Task<UserResponse> GetByIdAsync(int id);
    public Task<IList<UserResponse>> GetAllAsync();
}
