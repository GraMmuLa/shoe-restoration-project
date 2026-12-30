using MapsterMapper;
using ShoeRestorationProject.Repositories;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Infrastructure.Repositories;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Features.Conditions.Service;

public class ConditionService(
    IRepository<Condition, int> repository,
    IUnitOfWork unitOfWork,
    IMapper mapper) : IConditionService
{
    public async Task<ConditionResponse> AddAsync(ConditionRequest entity)
    {
        if (await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new UniqueObjectException("Condition already exists");

        var condition = await unitOfWork.ExecuteAsync(() =>
            repository.AddAsync(mapper.Map<Condition>(entity)));

        return await GetByIdAsync(condition.Id);
    }

    public async Task<ConditionResponse> UpdateAsync(int id, ConditionRequest conditionRequest)
    {
        var condition = await repository.GetWhenAsync(x => x.Id == id) ??
            throw new NotFoundException("Condition is not found");

        if(await repository.ExistsWhenAsync(x=>x.Id != id && x.Name == conditionRequest.Name))
            throw new UniqueObjectException("Condition with this name already exists");

        mapper.Map(conditionRequest, condition);

        return mapper.Map<ConditionResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Update(condition)));
    }


    public async Task<ConditionResponse> DeleteAsync(ConditionRequest entity)
    {
        if (!await repository.ExistsWhenAsync(x => x.Name == entity.Name))
            throw new NotFoundException("Condition not found");

        return mapper.Map<ConditionResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(mapper.Map<Condition>(entity))));
    }

    public async Task<ConditionResponse> DeleteAsync(int id)
    {
        var model = await repository.GetWhenAsync(x => x.Id == id) ??
            throw new NotFoundException("Condition not found");

        return mapper.Map<ConditionResponse>(await unitOfWork.ExecuteAsync(() =>
            repository.Delete(model)));
    }

    public async Task<ConditionResponse> GetByIdAsync(int id)
    {
        var model = await repository.GetWhenAsync(x => x.Id == id);

        return mapper.Map<ConditionResponse>(model ??
            throw new NotFoundException("Condition not found"));
    }

    public async Task<IList<ConditionResponse>> GetAllAsync() =>
        [.. (await repository.GetAllAsync()).Select(mapper.Map<ConditionResponse>)];
}