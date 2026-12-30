using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns ColorResponse if id is valid")]
    [Trait("Category", "ColorService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var color = CreateTestColor();
        
        var colorId = color.Id;
        var colorRequest = new ColorRequest("NewTestColorName");
        
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupUpdate(color);
        
        var actualResult = await _colorService.UpdateAsync(colorId, colorRequest);
        var expectedResult = new ColorResponse(colorId, colorRequest.Name);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "ColorService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var color = CreateTestColor();

        var colorId = color.Id + 1;
        var colorRequest = _mapper.Map<ColorRequest>(color);
        
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync((Color?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _colorService.UpdateAsync(colorId, colorRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other color")]
    [Trait("Category", "ColorService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var color1 = CreateTestColor();
        var color2 = new Color
        {
            Id = 2,
            Name = "Color2",
        };
        
        var color1Id = color1.Id;
        var colorRequest = new ColorRequest("Color2");

        _mockColorRepository.SetupGetWhenAsync(color1);
        _mockColorRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _colorService.UpdateAsync(color1Id, colorRequest));
    }

}