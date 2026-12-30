using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Conditions;
using ShoeRestorationProject.Features.Conditions.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.Conditions.Controller;

public class ConditionControllerTests
{
    private readonly MockConditionService _mockConditionService;
    private readonly ConditionController _conditionController;

    public ConditionControllerTests()
    {
        _mockConditionService = new MockConditionService();
        var logger = new Mock<ILogger<ConditionController>>();
        _conditionController = new ConditionController(_mockConditionService.Object, logger.Object);
    }

    private ConditionResponse CreateTestCondition()
    {
        return new ConditionResponse(1, "TestCondition");
    }

    private ConditionRequest CreateTestConditionRequest()
    {
        return new ConditionRequest("TestCondition");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "ConditionController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testConditionResponse = CreateTestCondition();
        var testConditionRequest = CreateTestConditionRequest();

        _mockConditionService.SetupAddAsync(testConditionResponse);

        _ = Assert.IsType<CreatedAtActionResult>(await _conditionController.Add(testConditionRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "ConditionController Tests")]
    public async Task Delete_Success_OkObjectResult()
    {
        var testConditionResponse = CreateTestCondition();

        _mockConditionService.SetupDeleteAsync(testConditionResponse);

        var response = Assert.IsType<OkObjectResult>(await _conditionController.Delete(testConditionResponse.Id));
        Assert.Equal(testConditionResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "ConditionController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockConditionService.SetupGetAllAsync(new List<ConditionResponse>());

        Assert.IsType<NoContentResult>((await _conditionController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "ConditionController Tests")]
    public async Task GetAll_NotEmptyList_OkObjectResult()
    {
        var expectedResult = new List<ConditionResponse>()
        {
            CreateTestCondition(),
            new(2, "Test Condition 2")
        };

        _mockConditionService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _conditionController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "ConditionController Tests")]
    public async Task GetById_Success_OkObjectResult()
    {
        var expectedResult = CreateTestCondition();

        _mockConditionService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _conditionController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OkObjectResult()
    {
        var expectedResult = CreateTestCondition();
        var testConditionRequest = CreateTestConditionRequest();

        _mockConditionService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _conditionController.Update(expectedResult.Id, testConditionRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}