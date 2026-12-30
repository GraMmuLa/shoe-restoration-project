using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Conditions.Service;

public partial class ConditionServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "DeleteAsync - returns ConditionResponse if conditionId is valid")]
    [Trait("Category", "ConditionService Tests")]
    public async Task DeleteAsync_ValidId_DtoResponse()
    {
        var condition = CreateTestCondition();

        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        
        _mockConditionRepository.SetupGetWhenAsync(condition);
        _mockConditionRepository.SetupDelete(condition);
        
        var actualResult = await _conditionService.DeleteAsync(condition.Id);
        var expectedResult = _mapper.Map<ConditionResponse>(condition);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "DeleteAsync - throws NotFoundException if conditionId is invalid")]
    [Trait("Category", "ConditionService Tests")]
    public async Task DeleteAsync_InvalidId_NotFoundException()
    {
        var condition = CreateTestCondition();
        
        var conditionId = condition.Id;
        
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        _mockConditionRepository.SetupExistsWhenAsync(false);
        
        await Assert.ThrowsAsync<NotFoundException>(() => _conditionService.DeleteAsync(conditionId));
    }
}