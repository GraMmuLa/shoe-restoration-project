using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Sizes.DTO;

namespace ShoeRestorationProject.Features.Sizes.Service;

public interface ISizeService : ICrudService<SizeRequest, SizeResponse, int>
{
}
