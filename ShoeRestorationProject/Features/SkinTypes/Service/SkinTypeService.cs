using MapsterMapper;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Infrastructure.Repositories;

namespace ShoeRestorationProject.Features.SkinTypes.Service;

public class SkinTypeService(IRepository<SkinType, int> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : ISkinTypeService
{
    public async Task<SkinTypeResponse> AddAsync(SkinTypeRequest entity)
    {
        if(await repository.ExistsWhenAsync(x=> x.Name == entity.Name))
            throw new UniqueObjectException("SkinType already exists");
        
        var skinType = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<SkinType>(entity)));

        return await GetByIdAsync(skinType.Id);
    }
    
    public async Task<SkinTypeResponse> UpdateAsync(int id, SkinTypeRequest skinTypeRequest)
    {
        var skinType = await repository.GetWhenAsync(x => x.Id == id)
                    ?? throw new NotFoundException("SkinType is not found");

        if(await repository.ExistsWhenAsync(x=>x.Id != id && x.Name == skinTypeRequest.Name))
            throw new UniqueObjectException("SkinType with this name already exists");

        mapper.Map(skinTypeRequest, skinType);
        
        return mapper.Map<SkinTypeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(skinType)));
    }


    public async Task<SkinTypeResponse> DeleteAsync(SkinTypeRequest entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new NotFoundException("SkinType not found");
            
        return mapper.Map<SkinTypeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<SkinType>(entity))));
    }
    
    public async Task<SkinTypeResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=> x.Id == id) ??
                    throw new NotFoundException("SkinType not found");
            
        return mapper.Map<SkinTypeResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<SkinTypeResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id);
        
        return mapper.Map<SkinTypeResponse>(model ??
            throw new NotFoundException("SkinType not found") );
    }

    public async Task<IList<SkinTypeResponse>> GetAllAsync() =>
        [..(await repository.GetAllAsync()).Select(mapper.Map<SkinTypeResponse>)];
}
