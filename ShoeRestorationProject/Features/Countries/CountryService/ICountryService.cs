using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Features.Countries.CountryService;

public interface ICountryService
{
    public Task<CountryResponse> AddAsync(CountryRequest entity);
    public Task<CountryResponse> UpdateAsync(int id, CountryRequest countryRequest);
    public Task<CountryResponse> DeleteAsync(CountryRequest entity);
    public Task<CountryResponse> DeleteAsync(int id);
    public Task<CountryResponse> GetByIdAsync(int id);
    public Task<IList<CountryResponse>> GetAllAsync();
}