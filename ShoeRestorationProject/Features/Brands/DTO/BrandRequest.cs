using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Features.Brands.DTO;

public record BrandRequest(string Name, string? Description, int CountryId);