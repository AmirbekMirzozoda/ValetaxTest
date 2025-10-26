using Domain.Common.Interfaces;

namespace Domain.Common.AbstractClasses;

public abstract class RepositorySpecification<T> : IRepositorySpec<T>
    where T : class, IEntity
{
    protected QueryBuilder<T> Query = new();

    public IQueryable<T> GetQueryable(IQueryable<T> q)
        => Query.GetQuery(q);

    public void Reset()
        => Query.Reset();
}