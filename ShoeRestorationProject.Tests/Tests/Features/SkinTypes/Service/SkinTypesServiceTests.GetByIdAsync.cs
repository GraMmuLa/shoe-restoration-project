using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SkinTypes.Service;

public partial class SkinTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns SkinTypeResponse if id is valid")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var skinType = CreateTestSkinType();
        var expectedResult = _mapper.Map<SkinTypeResponse>(skinType);
        
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        _mockSkinTypeRepository.SetupGetWhenAsync(skinType);
        
        var actualResult = await _skinTypesService.GetByIdAsync(skinType.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        _mockSkinTypeRepository.SetupGetWhenAsync((SkinType?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _skinTypesService.GetByIdAsync(requestId));
    }

}