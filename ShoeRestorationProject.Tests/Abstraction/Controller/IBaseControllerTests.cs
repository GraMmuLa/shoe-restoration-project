
namespace ShoeRestorationProject.Tests.Abstraction.Controller;

public interface IBaseControllerTests
{
    public Task AddAsync_Success_CreatedAtActionResult();
    public Task AddAsync_UniqueObject_ConflictObjectResult();
    public Task DeleteAsync_Success_OkObjectResult();
    public Task DeleteAsync_NotFound_NotFoundObjectResult();
    public Task GetAllAsync_NotEmptyList_OkObjectResult();
    public Task GetAllAsync_EmptyList_NoContentResult();
    public Task GetByIdAsync_Success_OkObjectResult();
    public Task GetByIdAsync_NotFound_NotFoundObjectResult();
    public Task UpdateAsync_Success_OkObjectResult();
    public Task UpdateAsync_NotFound_NotFoundObjectResult();
}
