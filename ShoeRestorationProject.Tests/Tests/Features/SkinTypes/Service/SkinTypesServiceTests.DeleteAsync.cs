using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SkinTypes.Service;

public partial class SkinTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns SkinTypeResponse if skinTypeId is valid")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var skinType = CreateTestSkinType();

        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        
        _mockSkinTypeRepository.SetupGetWhenAsync(skinType);
        _mockSkinTypeRepository.SetupDelete(skinType);
        
        var actualResult = await _skinTypesService.DeleteAsync(skinType.Id);
        var expectedResult = _mapper.Map<SkinTypeResponse>(skinType);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if skinTypeId is invalid")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var skinType = CreateTestSkinType();
        
        var skinTypeId = skinType.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        _mockSkinTypeRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _skinTypesService.DeleteAsync(skinTypeId));
    }
}