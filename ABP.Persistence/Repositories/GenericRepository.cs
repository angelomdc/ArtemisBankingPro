using ABP.Application.Interfaces.Repositories;
using ABP.Domain.Entities;
using ABP.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace ABP.Persistence.Repositories;

public class GenericRepository<T> : IGenericRepository<T>
    where T : BaseEntity
{
    protected readonly ApplicationDbContext Context;
    protected readonly DbSet<T> Entities;

    public GenericRepository(ApplicationDbContext context)
    {
        Context = context;
        Entities = context.Set<T>();
    }

    public async Task<IReadOnlyList<T>> GetAllAsync()
    {
        return await Entities.AsNoTracking().ToListAsync();
    }

    public async Task<T?> GetByIdAsync(int id)
    {
        return await Entities.FindAsync(id);
    }

    public async Task<T> AddAsync(T entity)
    {
        await Entities.AddAsync(entity);
        return entity;
    }

    public void Update(T entity)
    {
        entity.UpdatedAt = DateTime.UtcNow;
        Entities.Update(entity);
    }

    public void Delete(T entity)
    {
        Entities.Remove(entity);
    }
}
