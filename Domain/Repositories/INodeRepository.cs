using Domain.Entities;

namespace Domain.Repositories;

public interface INodeRepository : IRepository<Node>
{
    Task<Node?> GetByNameAsync(long? parentId, string name, CancellationToken cancellationToken = default);
}