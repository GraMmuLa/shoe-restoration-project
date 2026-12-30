using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns ColorResponse if id is valid")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var color = CreateTestColor();
        var expectedResult = _mapper.Map<ColorResponse>(color);
        
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync(color);
        
        var actualResult = await _colorService.GetByIdAsync(color.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        _mockColorRepository.SetupGetWhenAsync((Color?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _colorService.GetByIdAsync(requestId));
    }

}