using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.ShoeMeasurements.DTO;

namespace ShoeRestorationProject.Features.ShoeMeasurements.Service;

public interface IShoeMeasurementService : ICrudService<ShoeMeasurementRequest,
    ShoeMeasurementResponse, int>
{
}
