using System;
using ShoeRestorationProject.Features.ShoeTypes.DTO;

namespace ShoeRestorationProject.Features.ShoeTypes.Service;

public interface IShoeTypeService
{
    public Task<ShoeTypeResponse> AddAsync(ShoeTypeRequest requestObject);
    public Task<ShoeTypeResponse> UpdateAsync(int id, ShoeTypeRequest requestObject);
    public Task<ShoeTypeResponse> DeleteAsync(int id);
    public Task<ShoeTypeResponse> GetByIdAsync(int id);
    public Task<IList<ShoeTypeResponse>> GetAllAsync();
}
