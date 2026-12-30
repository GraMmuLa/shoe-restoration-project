using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.SizeMetrics.DTO;

namespace ShoeRestorationProject.Features.SizeMetrics.Service;

public interface ISizeMetricService : ICrudService<SizeMetricRequest, SizeMetricResponse, int>
{
}
