using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.ShoeImages.DTO;

namespace ShoeRestorationProject.Features.ShoeImages.Service;

public interface IShoeImageService : ICrudService<ShoeImageRequest, ShoeImageResponse, Guid>
{
}
