using MapsterMapper;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Features.Countries.Service;

public class CountryService(IRepository<Country, int> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : ICountryService
{
    public async Task<CountryResponse> AddAsync(CountryRequest entity)
    {
        if (await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new UniqueObjectException("Country already exists");

        var country = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<Country>(entity)));

        return await GetByIdAsync(country.Id);
    }

    public async Task<CountryResponse> UpdateAsync(int id, CountryRequest countryRequest)
    {
        if(await repository.ExistsWhenAsync(x=> x.Id != id &&
                (x.Name == countryRequest.Name || x.IsoCode == x.IsoCode)))
            throw new UniqueObjectException();

        var country = await repository.GetWhenAsync(x => x.Id == id)
                      ?? throw new NotFoundException("Country is not found");


        mapper.Map(countryRequest, country);

        return mapper.Map<CountryResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(country)));
    }


    public async Task<CountryResponse> DeleteAsync(CountryRequest entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new NotFoundException("Country not found");

        return mapper.Map<CountryResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<Country>(entity))));
    }

    public async Task<CountryResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x => x.Id == id) ??
            throw new NotFoundException("Country not found");

        return mapper.Map<CountryResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<CountryResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x => x.Id == id) ??
            throw new NotFoundException("Country not found");

        return mapper.Map<CountryResponse>(model);
    }

    public async Task<IList<CountryResponse>> GetAllAsync() =>
        [.. (await repository.GetAllAsync()).Select(mapper.Map<CountryResponse>)];
}