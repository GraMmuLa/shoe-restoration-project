using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;

namespace ShoeRestorationProject.Tests.Features.Colors.ColorServiceTests;

public partial class ColorServiceTests
{
    [Fact(DisplayName = "AddAsync returns ColorResponse if object successfully added")]
    [Trait("Category", "ColorService Tests")]
    public async Task AddAsync_Success_ColorResponse()
    {
        var color = CreateColor();
        var colorRequest = _mapper.Map<ColorRequest>(color);

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupAddAsync(color);

        var expectedResult = _mapper.Map<ColorResponse>(color);
        var actualResult = await _colorService.AddAsync(colorRequest);

        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "AddAsync throws UniqueObjectException if object already exists")]
    [Trait("Category", "ColorService Tests")]
    public async Task AddAsync_UniqueObjectException_AlreadyExists()
    {
        var color = CreateColor();
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _colorService.AddAsync(_mapper.Map<ColorRequest>(color)));
    }
}
