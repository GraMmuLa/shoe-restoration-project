using System.Linq.Expressions;
using Moq;
using ShoeRestorationProject.Infrastructure.Repositories;

namespace ShoeRestorationProject.Tests.Mocks.Repositories;

public class MockRepository<TModel, TId>
    where TModel : class
{

    public Mock<IRepository<TModel, TId>> Mock { get; set; }


    public IRepository<TModel, TId> Object
    {
        get => Mock.Object;
    }
    
    public MockRepository()
    {
        Mock = new Mock<IRepository<TModel, TId>>();
    }

    public void SetupGetWhenAsync(params TModel?[] returnValues)
    {
        var sequence = Mock
            .SetupSequence(repo => repo.GetWhenAsync(
                It.IsAny<Expression<Func<TModel, bool>>>(),
                It.IsAny<Expression<Func<TModel, object>>[]>()));

        foreach(TModel? returnValue in returnValues)
            sequence.ReturnsAsync(returnValue);
    }

    public void SetupGetAllAsync(IList<TModel> returnValue)
    {
        Mock
            .Setup(repo=>repo
            .GetAllAsync(It.IsAny<Expression<Func<TModel,object>>[]>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupExistsWhenAsync(params bool[] returnValues)
    {
        var sequence = Mock
            .SetupSequence(repo=>repo.ExistsWhenAsync(
                It.IsAny<Expression<Func<TModel, bool>>>()
            ));
        foreach(var returnValue in returnValues)
            sequence.ReturnsAsync(returnValue);
    }
    
    public void SetupAddAsync(TModel returnValue)
    {
        Mock
            .Setup(repo=>repo.AddAsync(It.IsAny<TModel>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupAddAsyncThrows()
    {
        Mock.Setup(repo => repo.AddAsync(It.IsAny<TModel>()))
            .ThrowsAsync( new Exception());
    }

    public void SetupDelete(TModel returnValue)
    {
        Mock
            .Setup(repo=>repo.Delete(It.IsAny<TModel>()))
            .Returns(returnValue);
    }

    public void SetupUpdate(TModel returnValue)
    {
        Mock
            .Setup(repo => repo.Update(It.IsAny<TModel>()))
            .Returns(returnValue);
    }
}