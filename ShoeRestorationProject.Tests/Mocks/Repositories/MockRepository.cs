using System.Linq.Expressions;
using Moq;
using ShoeRestorationProject.Models;
using ShoeRestorationProject.Repositories;

namespace ShoeRestorationProject.Tests.Mocks.Repositories;

public class MockRepository<TModel, TId> where TModel : class
{
    private readonly Mock<IRepository<TModel, TId>> _mockBrandRepository;

    public IRepository<TModel, TId> Object
    {
        get => _mockBrandRepository.Object;
    }
    
    public MockRepository()
    {
        _mockBrandRepository = new Mock<IRepository<TModel, TId>>();
    }

    public void SetupGetByPropertyAsync(TModel? returnValue)
    {
        _mockBrandRepository
            .Setup(repo => repo.GetByPropertyAsync(
                It.IsAny<Expression<Func<TModel, bool>>>(),
                It.IsAny<Expression<Func<TModel, object>>[]>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupGetAllAsync(IList<TModel> returnValue)
    {
        _mockBrandRepository
            .Setup(repo=>repo
            .GetAllAsync(It.IsAny<Expression<Func<TModel,object>>[]>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupExistsByPropertyAsync(bool returnValue)
    {
        _mockBrandRepository
            .Setup(repo=>repo.ExistsByPropertyAsync(
            It.IsAny<Expression<Func<TModel, bool>>>()))
            .ReturnsAsync(returnValue);
    }
    
    public void SetupAddAsync(TModel returnValue)
    {
        _mockBrandRepository
            .Setup(repo=>repo.AddAsync(It.IsAny<TModel>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupAddAsyncThrows()
    {
        _mockBrandRepository.Setup(repo => repo.AddAsync(It.IsAny<TModel>()))
            .ThrowsAsync( new Exception());
    }

    public void SetupDelete(TModel returnValue)
    {
        _mockBrandRepository
            .Setup(repo=>repo.Delete(It.IsAny<TModel>()))
            .Returns(returnValue);
    }

    public void SetupUpdate(TModel returnValue)
    {
        _mockBrandRepository
            .Setup(repo => repo.Update(It.IsAny<TModel>()))
            .Returns(returnValue);
    }
}