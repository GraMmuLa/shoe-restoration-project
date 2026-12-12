using System;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Tests.Features.Colors.ColorServiceTests;

public partial class ColorServiceTests
{
    private Color CreateColor()
    {
        return new Color()
        {
            Id = 1,
            Name = "Test Color"
        };
    }

    [Fact(DisplayName = "DeleteAsync returns ColorResponse if deleted successfully")]
    [Trait("Category", "ColorServiceTests")]
    public async Task DeleteAsync_Success_ColorResponse()
    {
        var color = CreateColor();
    
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupExistsWhenAsync(true);
        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupDelete(color);

        var expectedResult = _mapper.Map<ColorResponse>(color);
        var actualResult = await _colorService.DeleteAsync(color.Id);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync throws NotFoundException if color is not found")]
    [Trait("Category", "ColorService Tests")]
    public async Task DeleteAsync_NotFound_NotFoundException()
    {
        var color = CreateColor();

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _colorService.DeleteAsync(color.Id));
    }
}
