using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Features.Shoes.DTO;

namespace ShoeRestorationProject.Features.ShoeImages.DTO;

public record ShoeImageResponse(Guid Id, string Name, byte[] ImageData, ShoeResponse Shoe);