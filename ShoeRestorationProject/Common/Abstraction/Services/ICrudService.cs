using System;

namespace ShoeRestorationProject.Common.Abstraction.Services;

public interface ICrudService<TRequest, TResponse, TId>
{
    public Task<TResponse> AddAsync(TRequest requestObject);
    public Task<TResponse> UpdateAsync(TId id, TRequest requestObject);
    public Task<TResponse> DeleteAsync(TId id);
    public Task<TResponse> GetByIdAsync(TId id);
    public Task<IList<TResponse>> GetAllAsync();
}
