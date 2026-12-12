using MapsterMapper;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.ShoeImages.DTO;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Features.ShoeImages.Service;

public class ShoeImageService(IRepository<ShoeImage, Guid> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : IShoeImageService
{
    public async Task<ShoeImageResponse> AddAsync(ShoeImageRequest entity)
    {
        if (await repository.ExistsWhenAsync(x => x.Id == Guid.Empty))
            throw new UniqueObjectException("ShoeImage already exists");

        var shoeImage = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<ShoeImage>(entity)));

        return await GetByIdAsync(shoeImage.Id);
    }

    public async Task<ShoeImageResponse> UpdateAsync(Guid id, ShoeImageRequest shoeImageRequest)
    {
        var shoeImage = await repository.GetWhenAsync(x => x.Id == id)
                    ?? throw new NotFoundException("ShoeImage is not found");

        mapper.Map(shoeImageRequest, shoeImage);
        
        return mapper.Map<ShoeImageResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(shoeImage)));
    }


    public async Task<ShoeImageResponse> DeleteAsync(ShoeImageResponse entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Id == entity.Id))
            throw new NotFoundException("ShoeImage not found");
            
        return mapper.Map<ShoeImageResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<ShoeImage>(entity))));
    }
    
    public async Task<ShoeImageResponse> DeleteAsync(Guid id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id) ??
                    throw new NotFoundException("ShoeImage not found");
            
        return mapper.Map<ShoeImageResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<ShoeImageResponse> GetByIdAsync(Guid id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id);
        
        return mapper.Map<ShoeImageResponse>(model ??
            throw new NotFoundException("ShoeImage not found") );
    }

    public async Task<IList<ShoeImageResponse>> GetAllAsync() =>
        [..(await repository.GetAllAsync()).Select(mapper.Map<ShoeImageResponse>)];
}
