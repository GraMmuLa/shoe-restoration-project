using Moq;
using ShoeRestorationProject.Repositories;

namespace ShoeRestorationProject.Tests.Mocks;

public class MockUnitOfWork
{
    private readonly Mock<IUnitOfWork> _mockUnitOfWork;

    public IUnitOfWork Object
    {
        get => _mockUnitOfWork.Object;
    }

    public MockUnitOfWork()
    {
        _mockUnitOfWork = new Mock<IUnitOfWork>();
    }

    public void SetupExecute<T>()
    {
        _mockUnitOfWork.Setup(u => u.Execute(It.IsAny<Action>()))
            .Callback<Action>(action => action());
        _mockUnitOfWork.Setup(u => u.Execute(It.IsAny<Func<T>>()))
            .Returns((Func<T> action) => action());
    }

    public void SetupExecuteAsync<T>()
    {
        _mockUnitOfWork.Setup(u => u.ExecuteAsync(It.IsAny<Action>()))
            .Callback<Action>(action => action());
        _mockUnitOfWork.Setup(u => u.ExecuteAsync(It.IsAny<Func<Task<T>>>()))
            .Returns((Func<Task<T>> action) => action());
        _mockUnitOfWork.Setup(u => u.ExecuteAsync(It.IsAny<Func<T>>()))
            .ReturnsAsync((Func<T> action) => action());
        _mockUnitOfWork.Setup(u => u.ExecuteAsync(It.IsAny<Func<Task>>()))
            .Returns((Func<Task> action) => action());
    }
}