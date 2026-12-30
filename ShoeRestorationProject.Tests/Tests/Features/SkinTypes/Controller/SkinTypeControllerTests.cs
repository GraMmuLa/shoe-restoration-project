using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Features.SkinTypes;
using ShoeRestorationProject.Features.SkinTypes.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.SkinTypes.Controller;

public class SkinTypeControllerTests
{
    private readonly MockSkinTypeService _mockSkinTypeService;
    private readonly SkinTypeController _skinTypeController;

    public SkinTypeControllerTests()
    {
        _mockSkinTypeService = new MockSkinTypeService();
        var logger = new Mock<ILogger<SkinTypeController>>();
        _skinTypeController = new SkinTypeController(_mockSkinTypeService.Object,
            logger.Object);
    }

    private SkinTypeResponse CreateTestSkinTypeResponse()
    {
        return new SkinTypeResponse(1, "Test SkinType");
    }

    private CountryResponse CreateTestCountry()
    {
        return new CountryResponse(1, "Test Country", "IT");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "SkinTypeController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testSkinTypeResponse = CreateTestSkinTypeResponse();

        var skinTypeRequest = new SkinTypeRequest(testSkinTypeResponse.Name);

        _mockSkinTypeService.SetupAddAsync(testSkinTypeResponse);
        
        _ = Assert.IsType<CreatedAtActionResult>(await _skinTypeController.Add(skinTypeRequest));
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "SkinTypeController Tests")]
    public async Task Delete_Success_OKObjectResult()
    {
        var testSkinTypeResponse = CreateTestSkinTypeResponse();

        _mockSkinTypeService.SetupDeleteAsync(testSkinTypeResponse);
        
        var response = Assert.IsType<OkObjectResult>(await _skinTypeController.Delete(testSkinTypeResponse.Id));
        Assert.Equal(testSkinTypeResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "SkinTypeController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockSkinTypeService.SetupGetAllAsync(new List<SkinTypeResponse>());

        Assert.IsType<NoContentResult>((await _skinTypeController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "SkinTypeController Tests")]
    public async Task GetAll_NotEmptyList_OKObjectResult()
    {
        var expectedResult = new List<SkinTypeResponse>()
        {
            CreateTestSkinTypeResponse(),
            new(2, "Test SkinType 2")
        };

        _mockSkinTypeService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _skinTypeController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "SkinTypeController Tests")]
    public async Task GetById_Success_OKObjectResult()
    {
        var expectedResult = CreateTestSkinTypeResponse();

        _mockSkinTypeService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _skinTypeController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OKObjectResult()
    {
        var expectedResult = CreateTestSkinTypeResponse();
        
        var skinTypeRequest = new SkinTypeRequest(expectedResult.Name);

        _mockSkinTypeService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                await _skinTypeController.Update(expectedResult.Id, skinTypeRequest));
        Assert.Equal(expectedResult, response.Value);
    }
}
