using System;
using ShoeRestorationProject.Features.SkinTypes.DTO;

namespace ShoeRestorationProject.Features.SkinTypes.Service;

public interface ISkinTypeService
{
    public Task<SkinTypeResponse> AddAsync(SkinTypeRequest requestObject);
    public Task<SkinTypeResponse> UpdateAsync(int id, SkinTypeRequest requestObject);
    public Task<SkinTypeResponse> DeleteAsync(int id);
    public Task<SkinTypeResponse> GetByIdAsync(int id);
    public Task<IList<SkinTypeResponse>> GetAllAsync();
}
