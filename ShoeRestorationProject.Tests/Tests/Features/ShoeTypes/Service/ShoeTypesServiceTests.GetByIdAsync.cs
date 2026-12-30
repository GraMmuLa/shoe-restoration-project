using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.ShoeTypes.Service;

public partial class ShoeTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns ShoeTypeResponse if id is valid")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var shoeType = CreateTestShoeType();
        var expectedResult = _mapper.Map<ShoeTypeResponse>(shoeType);
        
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        _mockShoeTypeRepository.SetupGetWhenAsync(shoeType);
        
        var actualResult = await _shoeTypesService.GetByIdAsync(shoeType.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        _mockShoeTypeRepository.SetupGetWhenAsync((ShoeType?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _shoeTypesService.GetByIdAsync(requestId));
    }

}