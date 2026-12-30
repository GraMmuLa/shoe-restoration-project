using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using ShoeRestorationProject.Features.Countries.DTO;
using ShoeRestorationProject.Features.Roles;
using ShoeRestorationProject.Features.Roles.DTO;
using ShoeRestorationProject.Tests.Mocks.Services;

namespace ShoeRestorationProject.Tests.Tests.Features.Roles.Controller;

public class RoleControllerTests
{
    private readonly MockRoleService _mockRoleService;
    private readonly RoleController _roleController;

    public RoleControllerTests()
    {
        _mockRoleService = new MockRoleService();
        var logger = new Mock<ILogger<RoleController>>();
        _roleController = new RoleController(_mockRoleService.Object);
    }

    private RoleResponse CreateTestRole()
    {
        return new RoleResponse(1, "TestRole");
    }

    private CountryResponse CreateTestCountry()
    {
        return new CountryResponse(1, "Test Country", "IT");
    }

    [Fact(DisplayName = "Add - returns CreatedAtActionResult if object was added successfully")]
    [Trait("Category", "RoleController Tests")]
    public async Task Add_Success_CreatedAtActionResult()
    {
        var testRoleResponse = CreateTestRole();

        var roleRequest = new RoleRequest(testRoleResponse.Name);

        _mockRoleService.SetupAddAsync(testRoleResponse);
        
        _ = Assert.IsType<CreatedAtActionResult>((await _roleController.Add(roleRequest)).Result);
    }

    [Fact(DisplayName = "Delete - returns OkObjectResult if object was deleted successfully")]
    [Trait("Category", "RoleController Tests")]
    public async Task Delete_Success_OKObjectResult()
    {
        var testRoleResponse = CreateTestRole();

        _mockRoleService.SetupDeleteAsync(testRoleResponse);
        
        var response = Assert.IsType<OkObjectResult>((await _roleController.Delete(testRoleResponse.Id)).Result);
        Assert.Equal(testRoleResponse, response.Value);
    }

    [Fact(DisplayName = "GetAll - returns NoContentResult if list of response is empty")]
    [Trait("Category", "RoleController Tests")]
    public async Task GetAll_EmptyList_NoContentResult()
    {
        _mockRoleService.SetupGetAllAsync(new List<RoleResponse>());

        Assert.IsType<NoContentResult>((await _roleController.GetAll()).Result);
    }

    [Fact(DisplayName = "GetAll - returns OkObjectResult if list of response is not empty")]
    [Trait("Category", "RoleController Tests")]
    public async Task GetAll_NotEmptyList_OKObjectResult()
    {
        var expectedResult = new List<RoleResponse>()
        {
            CreateTestRole(),
            new(2, "Test Role 2")
        };

        _mockRoleService.SetupGetAllAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _roleController.GetAll()).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "GetById - returns OkObjectResult if id is valid")]
    [Trait("Category", "RoleController Tests")]
    public async Task GetById_Success_OKObjectResult()
    {
        var expectedResult = CreateTestRole();

        _mockRoleService.SetupGetByIdAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
            (await _roleController.GetById(expectedResult.Id)).Result);
        Assert.Equal(expectedResult, response.Value);
    }

    [Fact(DisplayName = "UpdateAsync - returns OkObjectResult if object was updated successfully")]
    public async Task UpdateAsync_Success_OKObjectResult()
    {
        var expectedResult = CreateTestRole();
        
        var roleRequest = new RoleRequest(expectedResult.Name);

        _mockRoleService.SetupUpdateAsync(expectedResult);

        var response = Assert.IsType<OkObjectResult>(
                (await _roleController.Update(expectedResult.Id, roleRequest)).Result);
        Assert.Equal(expectedResult, response.Value);
    }
}