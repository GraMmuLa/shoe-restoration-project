using System;
using ShoeRestorationProject.Features.Shoes.DTO;

namespace ShoeRestorationProject.Features.Shoes.Service;

public interface IShoeService
{
    public Task<ShoeResponse> AddAsync(ShoeRequest requestObject);
    public Task<ShoeResponse> UpdateAsync(int id, ShoeRequest requestObject);
    public Task<ShoeResponse> DeleteAsync(int id);
    public Task<ShoeResponse> GetByIdAsync(int id);
    public Task<IList<ShoeResponse>> GetAllAsync();
}
