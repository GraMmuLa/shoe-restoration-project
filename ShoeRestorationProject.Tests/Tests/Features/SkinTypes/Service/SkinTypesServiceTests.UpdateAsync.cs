using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SkinTypes.Service;

public partial class SkinTypesServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns SkinTypeResponse if id is valid")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var skinType = CreateTestSkinType();
        
        var skinTypeId = skinType.Id;
        var skinTypeRequest = _mapper.Map<SkinTypeRequest>(skinType);
        
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        _mockSkinTypeRepository.SetupGetWhenAsync(skinType);
        _mockSkinTypeRepository.SetupUpdate(skinType);
        
        var actualResult = await _skinTypesService.UpdateAsync(skinTypeId, skinTypeRequest);
        var expectedResult = _mapper.Map<SkinTypeResponse>(skinType);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var skinType = CreateTestSkinType();

        var skinTypeId = skinType.Id + 1;
        var skinTypeRequest = _mapper.Map<SkinTypeRequest>(skinType);
        
        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        _mockSkinTypeRepository.SetupGetWhenAsync((SkinType?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _skinTypesService.UpdateAsync(skinTypeId, skinTypeRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if skinType name already exists in other skin type")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var skinType1 = CreateTestSkinType();
        var skinType2 = new SkinType
        {
            Id = 2,
            Name = "SkinType2"
        };
        
        var skinType1Id = skinType1.Id;
        var skinTypeRequest = _mapper.Map<SkinTypeRequest>(skinType2);

        _mockSkinTypeRepository.SetupGetWhenAsync(skinType1);
        _mockSkinTypeRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _skinTypesService.UpdateAsync(skinType1Id, skinTypeRequest));
    }

}