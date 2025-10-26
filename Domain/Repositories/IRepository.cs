using Domain.Common.AbstractClasses;
using Domain.Common.Interfaces;

namespace Domain.Repositories;

public interface IRepository<TEntity> where TEntity : EntityBase
{
    Task<TEntity?> GetByIdAsync(long id, CancellationToken cancellationToken = default);
    IQueryable<TEntity> Queryable(IRepositorySpec<TEntity>? spec = null);
    Task<TEntity> AddAndSaveChangesAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task<TEntity> UpdateAndSaveChangesAsync(TEntity entity, CancellationToken cancellationToken = default);
    Task DeleteAndSaveChangesAsync(TEntity entity, CancellationToken cancellationToken = default);
}