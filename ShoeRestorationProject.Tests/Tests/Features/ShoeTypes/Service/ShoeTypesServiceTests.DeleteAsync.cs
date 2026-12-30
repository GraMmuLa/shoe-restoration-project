using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.ShoeTypes.Service;

public partial class ShoeTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns ShoeTypeResponse if shoeTypeId is valid")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var shoeType = CreateTestShoeType();

        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        
        _mockShoeTypeRepository.SetupGetWhenAsync(shoeType);
        _mockShoeTypeRepository.SetupDelete(shoeType);
        
        var actualResult = await _shoeTypesService.DeleteAsync(shoeType.Id);
        var expectedResult = _mapper.Map<ShoeTypeResponse>(shoeType);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if shoeTypeId is invalid")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var shoeType = CreateTestShoeType();
        
        var shoeTypeId = shoeType.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        _mockShoeTypeRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _shoeTypesService.DeleteAsync(shoeTypeId));
    }
}