using ShoeRestorationProject.Common.Exceptions;
using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Conditions.Service;

public partial class ConditionServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "AddAsync - returns ConditionResponse if Condition doesn't exist")]
    [Trait("Category", "ConditionService Tests")]
    public async Task AddAsync_Success_DtoResponse()
    {
        var condition = CreateTestCondition();
        var conditionRequest = _mapper.Map<ConditionRequest>(condition);

        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        
        _mockConditionRepository.SetupAddAsync(condition);
        _mockConditionRepository.SetupGetWhenAsync(condition);
        _mockConditionRepository.SetupExistsWhenAsync(false);

        var actualResult = await _conditionService.AddAsync(conditionRequest);
        var expectedResult = _mapper.Map<ConditionResponse>(condition);
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "AddAsync - throws UniqueObjectException if Condition already exists")]
    [Trait("Category", "ConditionService Tests")]
    public async Task AddAsync_AlreadyExists_UniqueObjectException()
    {
        var condition = CreateTestCondition();
        var conditionRequest = _mapper.Map<ConditionRequest>(condition);

        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        _mockConditionRepository.SetupExistsWhenAsync(true);
        
        await Assert.ThrowsAsync<UniqueObjectException>(() => _conditionService.AddAsync(conditionRequest));
    }
}