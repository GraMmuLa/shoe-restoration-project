using System;
using Moq;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "UpdateAsync returns ColorResponse if object updated successfully")]
    [Trait("Category", "ColorService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var color = CreateColor();
        var updatedColor = new Color
        {
            Id = 1,
            Name = "Changed Test Color"
        };

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupExistsWhenAsync(false);
        _mockColorRepository.SetupUpdate(updatedColor);

        var expectedResult = _mapper.Map<ColorResponse>(updatedColor);
        var actualResult = await _colorService.UpdateAsync(updatedColor.Id,
            _mapper.Map<ColorRequest>(updatedColor));

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync throws NotFoundException if color not found")]
    [Trait("Category", "ColorService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
        var color = CreateColor();
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync((Color?)null);
    
        await Assert.ThrowsAsync<NotFoundException>(() =>
            _colorService.UpdateAsync(color.Id, _mapper.Map<ColorRequest>(color)));
    }

    [Fact(DisplayName = "UpdateAsync throws UniqueObjectException if updated color name is unique and already exists")]
    [Trait("Category", "ColorService Tests")]
    public async Task UpdateAsync_UniqueName_AlreadyExistsException()
    {
        var color = CreateColor();

        _mockUnitOfWork.SetupExecuteAsync<Color>();

        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupExistsWhenAsync(true);


        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _colorService.UpdateAsync(color.Id, _mapper.Map<ColorRequest>(color)));
    }
}
