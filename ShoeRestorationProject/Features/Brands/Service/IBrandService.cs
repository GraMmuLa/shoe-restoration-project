using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Brands.DTO;

namespace ShoeRestorationProject.Features.Brands.Service;

public interface IBrandService : ICrudService<BrandRequest, BrandResponse, int>
{
}