using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Features.Brands.Service;

public interface IBrandService
{
    public Task<BrandResponse> AddAsync(BrandRequest requestObject);
    public Task<BrandResponse> UpdateAsync(int id, BrandRequest requestObject);
    public Task<BrandResponse> DeleteAsync(int id);
    public Task<BrandResponse> GetByIdAsync(int id);
    public Task<IList<BrandResponse>> GetAllAsync();
}