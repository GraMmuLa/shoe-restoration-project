using System;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Features.Colors.Service;

public interface IColorService
{
    public Task<ColorResponse> AddAsync(ColorRequest requestObject);
    public Task<ColorResponse> UpdateAsync(int id, ColorRequest requestObject);
    public Task<ColorResponse> DeleteAsync(int id);
    public Task<ColorResponse> GetByIdAsync(int id);
    public Task<IList<ColorResponse>> GetAllAsync();
}
