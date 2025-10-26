using Domain.Entities;

namespace Domain.Repositories;

public interface ITreeRepository : IRepository<Tree>
{
    Task<Tree?> GetByNameAsync(string name, CancellationToken cancellationToken = default);
}