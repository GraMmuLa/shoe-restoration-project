using MapsterMapper;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.Service;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Repositories;

namespace ShoeRestorationProject.Features.Brands.Service;

public class BrandService(
    IRepository<Brand, int> repository,
    ICountryService countryService,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IBrandService
{
    public async Task<BrandResponse> AddAsync(BrandRequest entity)
    {
        if (await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new UniqueObjectException("Brand already exists");

        try
        {
            _ = await countryService.GetByIdAsync(entity.CountryId);
            
            var brand = await unitOfWork.ExecuteAsync(() =>
                repository.AddAsync(mapper.Map<Brand>(entity)));
            return await GetByIdAsync(brand.Id);
        }
        catch (NotFoundException)
        {
            throw new BadRequestException("Country id not found or not provided");
        }
    }

    public async Task<BrandResponse> UpdateAsync(int id, BrandRequest brandRequest)
    {
        var brand = await repository.GetWhenAsync(x => x.Id == id)
                    ?? throw new NotFoundException("Brand is not found");
        
        if(await repository.ExistsWhenAsync(x=>x.Name == brandRequest.Name && x.Id != brand.Id))
            throw new UniqueObjectException("Brand with this name already exists");

        mapper.Map(brandRequest, brand);

        return mapper.Map<BrandResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(brand)));
    }


    public async Task<BrandResponse> DeleteAsync(BrandRequest entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new NotFoundException("Brand not found");

        return mapper.Map<BrandResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<Brand>(entity))));
    }

    public async Task<BrandResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x => x.Id == id) ??
                    throw new NotFoundException("Brand not found");

        return mapper.Map<BrandResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<BrandResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x => x.Id == id,
            x => x.Country);

        return mapper.Map<BrandResponse>(model ??
            throw new NotFoundException("Brand not found"));
    }

    public async Task<IList<BrandResponse>> GetAllAsync()
    {
        var result = await repository.GetAllAsync(x => x.Country);

        return [..result.Select(mapper.Map<BrandResponse>)];
    }
}