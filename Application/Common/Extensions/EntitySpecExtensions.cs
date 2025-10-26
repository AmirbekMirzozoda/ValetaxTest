using Domain.Common.Interfaces;

namespace Application.Common.Extensions;

public static class EntitySpecExtensions
{
    public static IEntitySpec<T, TFilter> GetFor<T, TFilter>(this IEntitySpec<T, TFilter> spec, TFilter? filter)
        where T : class, IEntity
        where TFilter : class
    {
        spec.Reset();
        spec.Handle(filter);

        return spec;
    }
}