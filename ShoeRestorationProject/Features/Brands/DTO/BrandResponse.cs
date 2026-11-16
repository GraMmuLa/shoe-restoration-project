using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Features.Brands.DTO;

public record BrandResponse(int Id, string Name, string? Description, CountryResponse Country);