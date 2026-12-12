using System;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;

namespace ShoeRestorationProject.Features.MeasurementProperties.Service;

public interface IMeasurementPropertyService
{
    public Task<MeasurementPropertyResponse> AddAsync(MeasurementPropertyRequest requestObject);
    public Task<MeasurementPropertyResponse> UpdateAsync(int id, MeasurementPropertyRequest requestObject);
    public Task<MeasurementPropertyResponse> DeleteAsync(int id);
    public Task<MeasurementPropertyResponse> GetByIdAsync(int id);
    public Task<IList<MeasurementPropertyResponse>> GetAllAsync();
}
