using System;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "DeleteAsync returns ColorResponse if deleted successfully")]
    [Trait("Category", "ColorServiceTests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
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
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var color = CreateColor();

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _colorService.DeleteAsync(color.Id));
    }
}
