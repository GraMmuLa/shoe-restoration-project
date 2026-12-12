using System.ComponentModel;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Tests.Features.Colors.ColorServiceTests;

public partial class ColorServiceTests
{
    [Fact(DisplayName = "GetAllAsync should return IList<BrandResponse> if list is not empty")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetAllAsync_NotEmpty_IListBrandResponse()
    {
        IList<Color> colors = new List<Color>
        {
            new() {
                Id = 1,
                Name = "Color1"
            },
            new() {
                Id = 2,
                Name = "Color2"
            }
        };

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetAllAsync(colors);

        var expectedColors = colors.Select(x => _mapper.Map<ColorResponse>(x)).ToList();
        var actualColors = await _colorService.GetAllAsync();

        Assert.True(expectedColors.Count == actualColors.Count);
        Assert.Equal(expectedColors, actualColors);
    }

    [Fact(DisplayName = "GetAllAsync should return empty IList<BrandResponse> if list is not empty")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetAllAsync_Empty_EmptyIListBrandResponse()
    {
        IList<Color> colors = new List<Color>();

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetAllAsync(colors);

        var actualResult = await _colorService.GetAllAsync();

        Assert.Empty(actualResult);
    }
}
