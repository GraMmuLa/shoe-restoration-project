using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.SkinTypes.DTO;

namespace ShoeRestorationProject.Features.SkinTypes.Service;

public interface ISkinTypeService : ICrudService<SkinTypeRequest, SkinTypeResponse, int>
{
}
