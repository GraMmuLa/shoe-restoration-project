using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;

namespace ShoeRestorationProject.Features.MeasurementProperties.Service;

public interface IMeasurementPropertyService : ICrudService<MeasurementPropertyRequest,
    MeasurementPropertyResponse, int>
{
}
