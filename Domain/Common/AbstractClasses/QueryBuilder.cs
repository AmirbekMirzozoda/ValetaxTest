using System.Linq.Expressions;

namespace Domain.Common.AbstractClasses;

public interface IQueryBuilder<T>
{
    IQueryBuilder<T> Where(Expression<Func<T, bool>> expression);
}

public class QueryBuilder<T> : IQueryBuilder<T>
{
    private List<Expression<Func<T, bool>>> _wheresExpressions = [];
    private List<Func<IQueryable<T>, IQueryable<T>>> _queryableGetters = [];

    public IQueryBuilder<T> Where(Expression<Func<T, bool>> expression)
    {
        _wheresExpressions.Add(expression);
        return this;
    }

    public void Reset()
    {
        _wheresExpressions = new List<Expression<Func<T, bool>>>();
        _queryableGetters = new List<Func<IQueryable<T>, IQueryable<T>>>();
    }

    private IQueryable<T> ApplyWheres(IQueryable<T> q)
    {
        return _wheresExpressions.Aggregate(q, (current, exp) => current.Where(exp));
    }

    private IQueryable<T> ApplyQueryable(IQueryable<T> q)
    {
        return _queryableGetters.Aggregate(q, (current, getter) => getter(current));
    }

    public IQueryable<T> GetQuery(IQueryable<T> q)
    {
        return ApplyQueryable(ApplyWheres(q));
    }
}