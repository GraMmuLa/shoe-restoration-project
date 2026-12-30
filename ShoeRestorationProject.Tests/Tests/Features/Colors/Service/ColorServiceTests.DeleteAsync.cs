using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns ColorResponse if colorId is valid")]
    [Trait("Category", "ColorService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var color = CreateTestColor();

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        
        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupDelete(color);
        
        var actualResult = await _colorService.DeleteAsync(color.Id);
        var expectedResult = _mapper.Map<ColorResponse>(color);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if colorId is invalid")]
    [Trait("Category", "ColorService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var color = CreateTestColor();
        
        var colorId = color.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _colorService.DeleteAsync(colorId));
    }
}