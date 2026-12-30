using MapsterMapper;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Features.SizeMetrics.DTO;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Infrastructure.Repositories;

namespace ShoeRestorationProject.Features.SizeMetrics.Service;

public class SizeMetricService(IRepository<SizeMetric, int> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : ISizeMetricService
{
    public async Task<SizeMetricResponse> AddAsync(SizeMetricRequest entity)
    {
        if(await repository.ExistsWhenAsync(x=> x.Name == entity.Name))
            throw new UniqueObjectException("SizeMetric already exists");
        
        var sizeMetric = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<SizeMetric>(entity)));

        return await GetByIdAsync(sizeMetric.Id);
    }
    
    public async Task<SizeMetricResponse> UpdateAsync(int id, SizeMetricRequest sizeMetricRequest)
    {
        var sizeMetric = await repository.GetWhenAsync(x => x.Id == id)
                    ?? throw new NotFoundException("SizeMetric is not found");

        if(await repository.ExistsWhenAsync(x=>x.Id != id && x.Name == sizeMetricRequest.Name))
            throw new UniqueObjectException("SizeMetric with this name already exists");

        mapper.Map(sizeMetricRequest, sizeMetric);
        
        return mapper.Map<SizeMetricResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(sizeMetric)));
    }


    public async Task<SizeMetricResponse> DeleteAsync(SizeMetricResponse entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Id == entity.Id))
            throw new NotFoundException("SizeMetric not found");
            
        return mapper.Map<SizeMetricResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<SizeMetric>(entity))));
    }
    
    public async Task<SizeMetricResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id) ??
                    throw new NotFoundException("SizeMetric not found");
            
        return mapper.Map<SizeMetricResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<SizeMetricResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id);
        
        return mapper.Map<SizeMetricResponse>(model ??
            throw new NotFoundException("SizeMetric not found") );
    }

    public async Task<IList<SizeMetricResponse>> GetAllAsync() =>
        [..(await repository.GetAllAsync()).Select(mapper.Map<SizeMetricResponse>)];
}
