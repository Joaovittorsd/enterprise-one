using System.Linq.Expressions;

namespace InnovaCode.Core.Models;

public interface IRepositoryBase<TEntity> where TEntity : Entity
{
    Task<IEnumerable<TEntity>> GetAsync(int skip, int take, Expression<Func<TEntity, bool>> filter = null);
    Task<TEntity> GetByIdAsync(Guid id);
    Task AddAsync(TEntity entity);
    Task UpdateAsync(TEntity entity);
    Task DeleteAsync(TEntity entity);
}
