namespace Domain.Common.Interfaces;

public interface IEntitySpec<TEntity, in TFilter> : IRepositorySpec<TEntity>
    where TEntity : IEntity
    where TFilter : class
{
    void HandleFilter(TFilter f);
    
    void Handle(TFilter? filter);
}