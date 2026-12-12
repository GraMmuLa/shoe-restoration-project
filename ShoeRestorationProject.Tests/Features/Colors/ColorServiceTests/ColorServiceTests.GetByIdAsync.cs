using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Tests.Features.Colors.ColorServiceTests;

public partial class ColorServiceTests
{
    [Fact(DisplayName = "GetByIdAsync returns ColorResponse if id exists")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetByIdAsync_IdExists_ColorResponse()
    {
        var color = new Color
        {
            Id = 1,
            Name = "TestColor"
        };

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync(color);

        var expectedResult = _mapper.Map<ColorResponse>(color);
        var actualResult = await _colorService.GetByIdAsync(color.Id);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "GetByIdAsync throws NotFoundException if id is invalid")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetByIdAsync_IdInvalid_NotFoundException()
    {
        var color = CreateColor();
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync((Color?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _colorService.GetByIdAsync(color.Id));
    }
}
