using System;

namespace ShoeRestorationProject.Tests.Abstraction.Service;

public interface IBaseServiceTests
{
    public Task AddAsync_Success_DtoResponse();
    public Task AddAsync_AlreadyExists_UniqueObjectException();
    public Task DeleteAsync_ValidId_DtoResponse();
    public Task DeleteAsync_InvalidId_NotFoundException();
    public Task GetAllAsync_NotEmptyTable_ListDtoResponse();
    public Task GetAllAsync_EmptyTable_EmptyListDtoResponse();
    public Task GetByIdAsync_ValidId_DtoResponse();
    public Task GetByIdAsync_InvalidId_NotFoundException();
    public Task UpdateAsync_ValidId_DtoResponse();
    public Task UpdateAsync_InvalidId_NotFoundException();
}
