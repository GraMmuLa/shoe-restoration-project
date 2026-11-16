using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Features.Shoes.DTO;

namespace ShoeRestorationProject.Features.ShoeTypes.DTO;

public record ShoeTypeResponse(int Id, string Name, string? Description,
    IList<ShoeResponse> Shoes);