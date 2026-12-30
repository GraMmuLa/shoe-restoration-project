using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Conditions.Service;

public partial class ConditionServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetByIdAsync - returns ConditionResponse if id is valid")]
    [Trait("Category", "ConditionService Tests")]
    public async Task GetByIdAsync_ValidId_DtoResponse()
    {
        var condition = CreateTestCondition();
        var expectedResult = _mapper.Map<ConditionResponse>(condition);
        
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        _mockConditionRepository.SetupGetWhenAsync(condition);
        
        var actualResult = await _conditionService.GetByIdAsync(condition.Id);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetByIdAsync - throws NotFoundException if id is not valid")]
    [Trait("Category", "ConditionService Tests")]
    public async Task GetByIdAsync_InvalidId_NotFoundException()
    {
        var requestId = 2;
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        _mockConditionRepository.SetupGetWhenAsync((Condition?)null);
        
        
        await Assert.ThrowsAsync<NotFoundException>(() => _conditionService.GetByIdAsync(requestId));
    }

}