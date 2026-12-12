using System;
using ShoeRestorationProject.Features.ShoeImages.DTO;

namespace ShoeRestorationProject.Features.ShoeImages.Service;

public interface IShoeImageService
{
    public Task<ShoeImageResponse> AddAsync(ShoeImageRequest requestObject);
    public Task<ShoeImageResponse> UpdateAsync(Guid id, ShoeImageRequest requestObject);
    public Task<ShoeImageResponse> DeleteAsync(Guid id);
    public Task<ShoeImageResponse> GetByIdAsync(Guid id);
    public Task<IList<ShoeImageResponse>> GetAllAsync();
}
