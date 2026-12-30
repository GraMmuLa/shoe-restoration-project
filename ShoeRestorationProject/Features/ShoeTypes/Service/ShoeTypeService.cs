using MapsterMapper;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Features.ShoeTypes.Service;

public class ShoeTypeService(IRepository<ShoeType, int> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : IShoeTypeService
{
    public async Task<ShoeTypeResponse> AddAsync(ShoeTypeRequest entity)
    {
        if(await repository.ExistsWhenAsync(x=> x.Name == entity.Name))
            throw new UniqueObjectException("ShoeType already exists");
        
        var shoeType = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<ShoeType>(entity)));

        return await GetByIdAsync(shoeType.Id);
    }
    
    public async Task<ShoeTypeResponse> UpdateAsync(int id, ShoeTypeRequest shoeTypeRequest)
    {
        var shoeType = await repository.GetWhenAsync(x => x.Id == id)
            ?? throw new NotFoundException("ShoeType is not found");

        if(await repository.ExistsWhenAsync(x=>x.Id != id && x.Name == shoeTypeRequest.Name))
            throw new UniqueObjectException("ShoeType with this name already exists");

        mapper.Map(shoeTypeRequest, shoeType);
        
        return mapper.Map<ShoeTypeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(shoeType)));
    }


    public async Task<ShoeTypeResponse> DeleteAsync(ShoeTypeResponse entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Id == entity.Id))
            throw new NotFoundException("ShoeType not found");
            
        return mapper.Map<ShoeTypeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<ShoeType>(entity))));
    }
    
    public async Task<ShoeTypeResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id) ??
                    throw new NotFoundException("ShoeType not found");
            
        return mapper.Map<ShoeTypeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<ShoeTypeResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id);
        
        return mapper.Map<ShoeTypeResponse>(model ??
            throw new NotFoundException("ShoeType not found") );
    }

    public async Task<IList<ShoeTypeResponse>> GetAllAsync() =>
        [..(await repository.GetAllAsync()).Select(mapper.Map<ShoeTypeResponse>)];
}
