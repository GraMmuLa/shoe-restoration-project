using MapsterMapper;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Shoes.DTO;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Features.Shoes.Service;

public class ShoeService(IRepository<Shoe, int> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : IShoeService
{
    public async Task<ShoeResponse> AddAsync(ShoeRequest entity)
    {
        if(await repository.ExistsWhenAsync(x=> x.Id == 0))
            throw new UniqueObjectException("Shoe already exists");
        
        var shoe = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<Shoe>(entity)));

        return await GetByIdAsync(shoe.Id);
    }
    
    public async Task<ShoeResponse> UpdateAsync(int id, ShoeRequest shoeRequest)
    {
        var shoe = await repository.GetWhenAsync(x => x.Id == id)
                    ?? throw new NotFoundException("Shoe is not found");

        mapper.Map(shoeRequest, shoe);
        
        return mapper.Map<ShoeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(shoe)));
    }


    public async Task<ShoeResponse> DeleteAsync(ShoeResponse entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Id == entity.Id))
            throw new NotFoundException("Shoe not found");
            
        return mapper.Map<ShoeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<Shoe>(entity))));
    }
    
    public async Task<ShoeResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id) ??
                    throw new NotFoundException("Shoe not found");
            
        return mapper.Map<ShoeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<ShoeResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id);
        
        return mapper.Map<ShoeResponse>(model ??
            throw new NotFoundException("Shoe not found") );
    }

    public async Task<IList<ShoeResponse>> GetAllAsync() =>
        [..(await repository.GetAllAsync()).Select(mapper.Map<ShoeResponse>)];
}
