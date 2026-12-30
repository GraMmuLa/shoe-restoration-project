using System;
using ShoeRestorationProject.Common.Abstraction.Services;
using ShoeRestorationProject.Features.Shoes.DTO;

namespace ShoeRestorationProject.Features.Shoes.Service;

public interface IShoeService : ICrudService<ShoeRequest, ShoeResponse, int>
{
}
