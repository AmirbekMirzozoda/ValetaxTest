namespace Domain.Common.Interfaces;

public interface IRepositorySpec<T> where T : IEntity
{
    public IQueryable<T> GetQueryable(IQueryable<T> q);

    public void Reset();
}