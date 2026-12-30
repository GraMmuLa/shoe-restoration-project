using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Features.ShoeTypes;
using ShoeRestorationProject.Features.ShoeTypes.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.ShoeTypes.Controller;

public class ShoeTypeControllerTests
{
    private readonly MockShoeTypeService _mockShoeTypeService;
    private readonly ShoeTypeController _shoeTypeController;

    public ShoeTypeControllerTests()
    {
        _mockShoeTypeService = new MockShoeTypeService();
        var logger = new Mock<ILogger<ShoeTypeController>>();
        _shoeTypeController = new ShoeTypeController(_mockShoeTypeService.Object,
            logger.Object);
    }

    private ShoeTypeResponse CreateTestShoeType()
    {
        return new ShoeTypeResponse(1, "TestShoeType", null, new List<int>());
    }

    private CountryResponse CreateTestCountry()
    {
        return new CountryResponse(1, "Test Country", "IT");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "ShoeTypeController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testShoeTypeResponse = CreateTestShoeType();

        var shoeTypeRequest = new ShoeTypeRequest(testShoeTypeResponse.Name, testShoeTypeResponse.Description);

        _mockShoeTypeService.SetupAddAsync(testShoeTypeResponse);
        
        _ = Assert.IsType<CreatedAtActionResult>(await _shoeTypeController.Add(shoeTypeRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "ShoeTypeController Tests")]
    public async Task Delete_Success_OKObjectResult()
    {
        var testShoeTypeResponse = CreateTestShoeType();

        _mockShoeTypeService.SetupDeleteAsync(testShoeTypeResponse);
        
        var response = Assert.IsType<OkObjectResult>(await _shoeTypeController.Delete(testShoeTypeResponse.Id));
        Assert.Equal(testShoeTypeResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "ShoeTypeController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockShoeTypeService.SetupGetAllAsync(new List<ShoeTypeResponse>());

        Assert.IsType<NoContentResult>((await _shoeTypeController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "ShoeTypeController Tests")]
    public async Task GetAll_NotEmptyList_OKObjectResult()
    {
        var expectedResult = new List<ShoeTypeResponse>()
        {
            CreateTestShoeType(),
            new(2, "Test Shoe Type 2", null, new List<int>())
        };

        _mockShoeTypeService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _shoeTypeController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "ShoeTypeController Tests")]
    public async Task GetById_Success_OKObjectResult()
    {
        var expectedResult = CreateTestShoeType();

        _mockShoeTypeService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _shoeTypeController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OKObjectResult()
    {
        var expectedResult = CreateTestShoeType();
        
        var shoeTypeRequest = new ShoeTypeRequest(expectedResult.Name, expectedResult.Description);

        _mockShoeTypeService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _shoeTypeController.Update(expectedResult.Id, shoeTypeRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}