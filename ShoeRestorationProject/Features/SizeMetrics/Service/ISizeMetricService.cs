using System;
using ShoeRestorationProject.Features.SizeMetrics.DTO;

namespace ShoeRestorationProject.Features.SizeMetrics.Service;

public interface ISizeMetricService
{
    public Task<SizeMetricResponse> AddAsync(SizeMetricRequest requestObject);
    public Task<SizeMetricResponse> UpdateAsync(int id, SizeMetricRequest requestObject);
    public Task<SizeMetricResponse> DeleteAsync(int id);
    public Task<SizeMetricResponse> GetByIdAsync(int id);
    public Task<IList<SizeMetricResponse>> GetAllAsync();
}
