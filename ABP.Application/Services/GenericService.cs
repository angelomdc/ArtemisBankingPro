using ABP.Application.Interfaces.Repositories;
using ABP.Application.Interfaces.Services;
using ABP.Domain.Entities;

namespace ABP.Application.Services;

public class GenericService<T> : IGenericService<T>
    where T : BaseEntity
{
    protected readonly IGenericRepository<T> Repository;
    protected readonly IUnitOfWork UnitOfWork;

    public GenericService(
        IGenericRepository<T> repository,
        IUnitOfWork unitOfWork)
    {
        Repository = repository;
        UnitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await Repository.GetAllAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await Repository.GetByIdAsync(id);
    }
}
