using ShoeRestorationProject.Domain.Models;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Tests.Abstraction.Service;

namespace ShoeRestorationProject.Tests.Features.Conditions.Service;

public partial class ConditionServiceTests : IBaseServiceTests
{
    [Fact(DisplayName = "GetAllAsync - returns IList<ConditionResponse> with data")]
    [Trait("Category", "ConditionService Tests")]
    public async Task GetAllAsync_NotEmptyTable_ListDtoResponse()
    {
        IList<Condition> conditions = new List<Condition>()
        {
            new() { Id = 1, Name = "Condition1" },
            new() { Id = 2, Name = "Condition2" }
        };
        
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        
        _mockConditionRepository.SetupGetAllAsync(conditions);
        
        var actualResult = await _conditionService.GetAllAsync();
        var expectedResult = conditions.Select(condition=>_mapper.Map<ConditionResponse>(condition)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
    
    [Fact(DisplayName = "GetAllAsync - returns empty IList<ConditionResponse>")]
    [Trait("Category", "ConditionService Tests")]
    public async Task GetAllAsync_EmptyTable_EmptyListDtoResponse()
    {
        IList<Condition> conditions = new List<Condition>();
        
        _mockUnitOfWork.SetupExecuteAsync<Condition>();
        
        _mockConditionRepository.SetupGetAllAsync(conditions);
        

        var actualResult = await _conditionService.GetAllAsync();
        var expectedResult = conditions.Select(condition=>_mapper.Map<ConditionResponse>(condition)).ToList();
        
        Assert.Equal(expectedResult, actualResult);
    }
}