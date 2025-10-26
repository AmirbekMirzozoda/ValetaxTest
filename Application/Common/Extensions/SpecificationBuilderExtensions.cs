using System.Linq.Expressions;
using Domain.Common.AbstractClasses;

namespace Application.Common.Extensions;

public static class SpecificationBuilderExtensions
{
    public static IQueryBuilder<T> WhereNext<T>(this IQueryBuilder<T> builder, object? include,
        Expression<Func<T, bool>> expression)
    {
        if (include != null) builder.Where(expression);
        return builder;
    }
}