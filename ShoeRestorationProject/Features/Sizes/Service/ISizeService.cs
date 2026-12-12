using System;
using ShoeRestorationProject.Features.Sizes.DTO;

namespace ShoeRestorationProject.Features.Sizes.Service;

public interface ISizeService
{
    public Task<SizeResponse> AddAsync(SizeRequest requestObject);
    public Task<SizeResponse> UpdateAsync(int id, SizeRequest requestObject);
    public Task<SizeResponse> DeleteAsync(int id);
    public Task<SizeResponse> GetByIdAsync(int id);
    public Task<IList<SizeResponse>> GetAllAsync();
}
