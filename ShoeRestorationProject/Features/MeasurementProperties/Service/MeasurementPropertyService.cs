using MapsterMapper;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Features.MeasurementProperties.Service;

public class MeasurementPropertyService(IRepository<MeasurementProperty, int> repository,
    IUnitOfWork unitOfWork, IMapper mapper) : IMeasurementPropertyService
{
    public async Task<MeasurementPropertyResponse> AddAsync(MeasurementPropertyRequest entity)
    {
        if(await repository.ExistsWhenAsync(x=> x.Name == entity.Name))
            throw new UniqueObjectException("MeasurementProperty already exists");
        
        var measurementProperty = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<MeasurementProperty>(entity)));

        return await GetByIdAsync(measurementProperty.Id);
    }
    
    public async Task<MeasurementPropertyResponse> UpdateAsync(int id, MeasurementPropertyRequest measurementPropertyRequest)
    {
        var measurementProperty = await repository.GetWhenAsync(x => x.Id == id) ??
            throw new NotFoundException("MeasurementProperty is not found");

        if(await repository.ExistsWhenAsync(x=>x.Id != id && x.Name == measurementPropertyRequest.Name))
            throw new UniqueObjectException("MeasurementProperty with this name already exists");

        mapper.Map(measurementPropertyRequest, measurementProperty);
        
        return mapper.Map<MeasurementPropertyResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(measurementProperty)));
    }


    public async Task<MeasurementPropertyResponse> DeleteAsync(MeasurementPropertyResponse entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Id == entity.Id))
            throw new NotFoundException("MeasurementProperty not found");
            
        return mapper.Map<MeasurementPropertyResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<MeasurementProperty>(entity))));
    }
    
    public async Task<MeasurementPropertyResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id) ??
                    throw new NotFoundException("MeasurementProperty not found");
            
        return mapper.Map<MeasurementPropertyResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<MeasurementPropertyResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x=>x.Id == id);
        
        return mapper.Map<MeasurementPropertyResponse>(model ??
            throw new NotFoundException("MeasurementProperty not found") );
    }

    public async Task<IList<MeasurementPropertyResponse>> GetAllAsync() =>
        [..(await repository.GetAllAsync()).Select(mapper.Map<MeasurementPropertyResponse>)];
}
