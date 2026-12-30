using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Colors.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Colors.Service;

public partial class ColorServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<ColorResponse> with data")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<Color> colors = new List<Color>()
        {
            new() { Id = 1, Name = "Color1" },
            new() { Id = 2, Name = "Color2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        
        _mockColorRepository.SetupGetAllAsync(colors);
        
        var actualResult = await _colorService.GetAllAsync();
        var expectedResult = colors.Select(color=>_mapper.Map<ColorResponse>(color)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<ColorResponse>")]
    [Trait("Category", "ColorService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<Color> colors = new List<Color>();
        
        _mockUnitOfWork.SetupExecuteAsync<Color>();
        
        _mockColorRepository.SetupGetAllAsync(colors);
        

        var actualResult = await _colorService.GetAllAsync();
        var expectedResult = colors.Select(color=>_mapper.Map<ColorResponse>(color)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}