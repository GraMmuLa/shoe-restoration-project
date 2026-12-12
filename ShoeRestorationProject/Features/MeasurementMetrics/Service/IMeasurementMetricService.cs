using System;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;

namespace ShoeRestorationProject.Features.MeasurementMetrics.Service;

public interface IMeasurementMetricService
{
    public Task<MeasurementMetricResponse> AddAsync(MeasurementMetricRequest requestObject);
    public Task<MeasurementMetricResponse> UpdateAsync(int id, MeasurementMetricRequest requestObject);
    public Task<MeasurementMetricResponse> DeleteAsync(int id);
    public Task<MeasurementMetricResponse> GetByIdAsync(int id);
    public Task<IList<MeasurementMetricResponse>> GetAllAsync();
}
