using System.Linq.Expressions;
using Moq;
using ShoeRestorationProject.Models;
using ShoeRestorationProject.Repositories;

namespace ShoeRestorationProject.Tests.Mocks.Repositories;

public class MockBrandRepository
{
    private readonly Mock<IRepository<Brand, int>> _mockBrandRepository;

    public IRepository<Brand, int> Object
    {
        get => _mockBrandRepository.Object;
    }
    
    public MockBrandRepository()
    {
        _mockBrandRepository = new Mock<IRepository<Brand, int>>();
    }

    public void SetupGetByPropertyAsync(Brand? returnValue)
    {
        _mockBrandRepository
            .Setup(repo => repo.GetByPropertyAsync(
                It.IsAny<Expression<Func<Brand, bool>>>(),
                It.IsAny<Expression<Func<Brand, object>>[]>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupGetAllAsync(IList<Brand> returnValue)
    {
        _mockBrandRepository
            .Setup(repo=>repo
            .GetAllAsync(It.IsAny<Expression<Func<Brand,object>>[]>()))
            .ReturnsAsync(returnValue);
    }

    public void SetupExistsByPropertyAsync(bool returnValue)
    {
        _mockBrandRepository
            .Setup(repo=>repo.ExistsByPropertyAsync(
            It.IsAny<Expression<Func<Brand, bool>>>()))
            .ReturnsAsync(returnValue);
    }
    
    public void SetupAddAsync(Brand brand)
    {
        _mockBrandRepository
            .Setup(repo=>repo.AddAsync(It.IsAny<Brand>()))
            .ReturnsAsync(brand);
    }

    public void SetupDelete(Brand brand)
    {
        _mockBrandRepository
            .Setup(repo=>repo.Delete(It.IsAny<Brand>()))
            .Returns(brand);
    }

    public void SetupUpdate(Brand brand)
    {
        _mockBrandRepository
            .Setup(repo => repo.Update(It.IsAny<Brand>()))
            .Returns(brand);
    }
}