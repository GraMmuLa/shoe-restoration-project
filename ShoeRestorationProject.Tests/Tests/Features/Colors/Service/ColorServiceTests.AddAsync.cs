using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns ColorResponse if Color doesn't exist")]
    [Trait("Category", "ColorService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var color = CreateTestColor();
        var colorRequest = _mapper.Map<ColorRequest>(color);

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        
        _mockColorRepository.SetupAddAsync(color);
        _mockColorRepository.SetupGetWhenAsync(color);
        _mockColorRepository.SetupExistsWhenAsync(false);

        var actualResult = await _colorService.AddAsync(colorRequest);
        var expectedResult = _mapper.Map<ColorResponse>(color);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if Color already exists")]
    [Trait("Category", "ColorService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var color = CreateTestColor();
        var colorRequest = _mapper.Map<ColorRequest>(color);

        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _colorService.AddAsync(colorRequest));
    }
}