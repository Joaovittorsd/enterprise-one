using InnovaCode.Core.Models;
using InnovaCode.Data.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace InnovaCode.Data.Repositories;

public class RepositoryBase<TEntity> : IRepositoryBase<TEntity> where TEntity : Entity
{
    public readonly DbSet<TEntity> _DbSet;
    public readonly AppDbContext _AppDbContext;

    public RepositoryBase(AppDbContext appContext)
    {
        _DbSet = appContext.Set<TEntity>();
        _AppDbContext = appContext;
    }

    public async Task<IEnumerable<TEntity>> GetAsync(int skip, int take, Expression<Func<TEntity, bool>> filter = null)
    {
        var query = _DbSet.AsQueryable();

        if (filter is not null)
            query = query.Where(filter);

        query = query
            .Skip(skip)
            .Take(take)
            .AsNoTracking();

        return await query.ToListAsync();
    }

    public async Task<TEntity> GetByIdAsync(Guid id)
    {
        return await _DbSet.FindAsync(id);
    }

    public async Task AddAsync(TEntity entity)
    {
        await _DbSet.AddAsync(entity);
        await _AppDbContext.SaveChangesAsync();
    }

    public async Task UpdateAsync(TEntity entity)
    {
        _DbSet.Update(entity);
        await _AppDbContext.SaveChangesAsync();
    }

    public async Task DeleteAsync(TEntity entity)
    {
        _DbSet.Remove(entity);
        await _AppDbContext.SaveChangesAsync();
    }
}
