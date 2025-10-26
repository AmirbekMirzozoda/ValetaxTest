using Domain.Common.Interfaces;

namespace Domain.Common.AbstractClasses;

public abstract class EntitySpecBase<T, TFilter> : RepositorySpecification<T>,
    IEntitySpec<T, TFilter>
    where T : class, IEntity
    where TFilter : class
{
    public virtual void HandleFilter(TFilter f)
    {
    }

    public void Handle(TFilter? filter)
    {
        if (filter != null) HandleFilter(filter);
    }
}