using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Features.Colors.Service;

public interface IColorService : ICrudService<ColorRequest, ColorResponse, int>
{
}
