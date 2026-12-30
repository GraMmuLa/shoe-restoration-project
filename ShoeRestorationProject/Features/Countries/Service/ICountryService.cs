using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Features.Countries.Service;

public interface ICountryService : ICrudService<CountryRequest, CountryResponse, int>
{
}