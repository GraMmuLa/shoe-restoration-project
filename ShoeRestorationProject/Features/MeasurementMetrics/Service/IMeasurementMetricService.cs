using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.MeasurementMetrics.DTO;

namespace ShoeRestorationProject.Features.MeasurementMetrics.Service;

public interface IMeasurementMetricService : ICrudService<MeasurementMetricRequest,
    MeasurementMetricResponse, int>
{
}
