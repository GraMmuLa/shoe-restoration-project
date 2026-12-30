using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.ShoeTypes.Service;

public partial class ShoeTypesServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns ShoeTypeResponse if id is valid")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var shoeType = CreateTestShoeType();
        
        var shoeTypeId = shoeType.Id;
        var shoeTypeRequest = _mapper.Map<ShoeTypeRequest>(shoeType);
        
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        _mockShoeTypeRepository.SetupGetWhenAsync(shoeType);
        _mockShoeTypeRepository.SetupUpdate(shoeType);
        
        var actualResult = await _shoeTypesService.UpdateAsync(shoeTypeId, shoeTypeRequest);
        var expectedResult = _mapper.Map<ShoeTypeResponse>(shoeType);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
                var shoeType = CreateTestShoeType();

        var shoeTypeId = shoeType.Id + 1;
        var shoeTypeRequest = _mapper.Map<ShoeTypeRequest>(shoeType);
        
        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        _mockShoeTypeRepository.SetupGetWhenAsync((ShoeType?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _shoeTypesService.UpdateAsync(shoeTypeId, shoeTypeRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if shoeType name already exists in other shoeType")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var shoeType1 = CreateTestShoeType();
        var shoeType2 = new ShoeType
        {
            Id = 2,
            Name = "ShoeType2"
        };
        
        var shoeType1Id = shoeType1.Id;
        var shoeTypeRequest = _mapper.Map<ShoeTypeRequest>(shoeType2);

        _mockShoeTypeRepository.SetupGetWhenAsync(shoeType1);
        _mockShoeTypeRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _shoeTypesService.UpdateAsync(shoeType1Id, shoeTypeRequest));
    }

}