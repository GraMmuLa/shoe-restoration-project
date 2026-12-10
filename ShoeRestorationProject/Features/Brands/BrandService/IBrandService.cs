using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Features.Brands;

public interface IBrandService
{
    public Task<BrandResponse> AddAsync(BrandRequest entity);
    public Task<BrandResponse> UpdateAsync(int id, BrandRequest brandRequest);
    public Task<BrandResponse> DeleteAsync(BrandRequest entity);
    public Task<BrandResponse> DeleteAsync(int id);
    public Task<BrandResponse> GetByIdAsync(int id);
    public Task<IList<BrandResponse>> GetAllAsync();
}