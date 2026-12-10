using ShoeRestorationProject.Features.Brands.DTO;
using ShoeRestorationProject.Features.Countries.DTO;

namespace ShoeRestorationProject.Tests.Features.Brands.BrandController;

public partial class BrandControllerTests
{
    [Fact(DisplayName = "GetAllAsync returns IList<BrandResponse> with data if brands exist")]
    [Trait("Category", "BrandController Tests")]
    public async Task GetAllAsync_NotEmptyList_ReturnsIListBrandResponse()
    {
        IList<BrandResponse> brands = new List<BrandResponse>()
        {
            new BrandResponse(1, "Brand 1", "Brand 1 description",
                new CountryResponse(1, "Country 1", "CO")),
            new BrandResponse(2, "Brand 2", "Brand 2 description",
                new CountryResponse(2, "Country 2", "CT")),
            new BrandResponse(3, "Brand 3", "Brand 3 description",
                new CountryResponse(1, "Country 1", "CO")),
        };
        
        _mockBrandService.SetupGetAllAsync(brands);
        
        var actualResult = 
        
        Assert.
    }
}