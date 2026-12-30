using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.ShoeTypes.Service;

public partial class ShoeTypesServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns ShoeTypeResponse if object was added successfully")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var shoeType = CreateTestShoeType();
        var shoeTypeRequest = _mapper.Map<ShoeTypeRequest>(shoeType);

        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        
        _mockShoeTypeRepository.SetupAddAsync(shoeType);
        _mockShoeTypeRepository.SetupGetWhenAsync(shoeType);
        _mockShoeTypeRepository.SetupExistsWhenAsync(false);

        var actualResult = await _shoeTypesService.AddAsync(shoeTypeRequest);
        var expectedResult = _mapper.Map<ShoeTypeResponse>(shoeType);
        
        //TODO
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if ShoeType already exists")]
    [Trait("Category", "ShoeTypesService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var shoeType = CreateTestShoeType();
        var shoeTypeRequest = _mapper.Map<ShoeTypeRequest>(shoeType);

        _mockUnitOfWork.SetupExecuteAsync<ShoeType>();
        _mockShoeTypeRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _shoeTypesService.AddAsync(shoeTypeRequest));
    }
}