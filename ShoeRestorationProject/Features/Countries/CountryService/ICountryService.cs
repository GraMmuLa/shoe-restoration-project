using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Features.Countries.Service;

public interface ICountryService
{
    public Task<CountryResponse> AddAsync(CountryRequest requestObject);
    public Task<CountryResponse> UpdateAsync(int id, CountryRequest requestObject);
    public Task<CountryResponse> DeleteAsync(CountryRequest requestObject);
    public Task<CountryResponse> DeleteAsync(int id);
    public Task<CountryResponse> GetByIdAsync(int id);
    public Task<IList<CountryResponse>> GetAllAsync();
}