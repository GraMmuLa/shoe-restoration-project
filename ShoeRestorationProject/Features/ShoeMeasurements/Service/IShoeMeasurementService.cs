using System;
using ShoeRestorationProject.Features.ShoeMeasurements.DTO;

namespace ShoeRestorationProject.Features.ShoeMeasurements.Service;

public interface IShoeMeasurementService
{
    public Task<ShoeMeasurementResponse> AddAsync(ShoeMeasurementRequest requestObject);
    public Task<ShoeMeasurementResponse> UpdateAsync(int id, ShoeMeasurementRequest requestObject);
    public Task<ShoeMeasurementResponse> DeleteAsync(int id);
    public Task<ShoeMeasurementResponse> GetByIdAsync(int id);
    public Task<IList<ShoeMeasurementResponse>> GetAllAsync();
}
