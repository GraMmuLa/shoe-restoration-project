using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.ShoeTypes.DTO;

namespace ShoeRestorationProject.Features.ShoeTypes.Service;

public interface IShoeTypeService : ICrudService<ShoeTypeRequest, ShoeTypeResponse, int>
{
}
