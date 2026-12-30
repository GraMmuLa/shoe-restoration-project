using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Conditions.Service;

public partial class ConditionServiceTests : IBaseServiceTests
{

    [Fact(DisplayName = "UpdateAsync - returns ConditionResponse if id is valid")]
    [Trait("Category", "ConditionService Tests")]
    public async Task UpdateAsync_ValidId_DtoResponse()
    {
        var condition = CreateTestCondition();
        
        var conditionId = condition.Id;
        var conditionRequest = _mapper.Map<ConditionRequest>(condition);
        
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        _mockConditionRepository.SetupGetWhenAsync(condition);
        _mockConditionRepository.SetupUpdate(condition);
        
        var actualResult = await _conditionService.UpdateAsync(conditionId, conditionRequest);
        var expectedResult = _mapper.Map<ConditionResponse>(condition);
        
        Assert.Equal(expectedResult, actualResult);
    }

    [Fact(DisplayName = "UpdateAsync - throws NotFoundException if id is invalid")]
    [Trait("Category", "ConditionService Tests")]
    public async Task UpdateAsync_InvalidId_NotFoundException()
    {
        var condition = CreateTestCondition();

        var conditionId = condition.Id + 1;
        var conditionRequest = _mapper.Map<ConditionRequest>(condition);
        
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        _mockConditionRepository.SetupGetWhenAsync((Condition?)null);

        await Assert.ThrowsAsync<NotFoundException>(() => _conditionService.UpdateAsync(conditionId, conditionRequest));
    }

    [Fact(DisplayName = "UpdateAsync - throws UniqueObjectException if object name already exists in other condition")]
    [Trait("Category", "ConditionService Tests")]
    public async Task UpdateAsync_UniqueName_UniqueObjectException()
    {
        var condition1 = CreateTestCondition();
        var condition2 = new Condition
        {
            Id = 2,
            Name = "Condition2",
        };
        
        var condition1Id = condition1.Id;
        var conditionRequest = _mapper.Map<ConditionRequest>(condition2);

        _mockConditionRepository.SetupGetWhenAsync(condition1);
        _mockConditionRepository.SetupExistsWhenAsync(true);

        await Assert.ThrowsAsync<UniqueObjectException>(() =>
            _conditionService.UpdateAsync(condition1Id, conditionRequest));
    }

}