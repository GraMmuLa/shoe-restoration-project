using System;
using ShoeRestorationProject.Features.Conditions.DTO;

namespace ShoeRestorationProject.Features.Conditions.Service;

public interface IConditionService
{
    public Task<ConditionResponse> AddAsync(ConditionRequest requestObject);
    public Task<ConditionResponse> UpdateAsync(int id, ConditionRequest requestObject);
    public Task<ConditionResponse> DeleteAsync(int id);
    public Task<ConditionResponse> GetByIdAsync(int id);
    public Task<IList<ConditionResponse>> GetAllAsync();
}
