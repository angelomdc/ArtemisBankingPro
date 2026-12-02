using ABP.Domain.Entities;

namespace ABP.Application.Interfaces.Services;

public interface IGenericService<T> where T : BaseEntity
{
    Task<IReadOnlyList<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
}
