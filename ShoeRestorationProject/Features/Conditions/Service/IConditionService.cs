using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Conditions.DTO;

namespace ShoeRestorationProject.Features.Conditions.Service;

public interface IConditionService : ICrudService<ConditionRequest, ConditionResponse, int>
{
}
