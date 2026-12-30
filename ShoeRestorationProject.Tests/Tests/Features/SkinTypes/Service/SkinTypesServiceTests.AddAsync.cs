using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.SkinTypes.Service;

public partial class SkinTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns SkinTypeResponse if SkinType doesn't exist")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var skinType = CreateTestSkinType();
        var skinTypeRequest = _mapper.Map<SkinTypeRequest>(skinType);

        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        
        _mockSkinTypeRepository.SetupAddAsync(skinType);
        _mockSkinTypeRepository.SetupGetWhenAsync(skinType);
        _mockSkinTypeRepository.SetupExistsWhenAsync(false);

        var actualResult = await _skinTypesService.AddAsync(skinTypeRequest);
        var expectedResult = _mapper.Map<SkinTypeResponse>(skinType);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if SkinType already exists")]
    [Trait("Category", "SkinTypesService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var skinType = CreateTestSkinType();
        var skinTypeRequest = _mapper.Map<SkinTypeRequest>(skinType);

        _mockUnitOfWork.SetupExecuteAsync<SkinType>();
        _mockSkinTypeRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _skinTypesService.AddAsync(skinTypeRequest));
    }
}