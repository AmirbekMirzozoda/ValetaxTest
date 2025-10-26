using Domain.Entities;

namespace Domain.Repositories;

public interface IUserRepository : IRepository<User>
{
    Task<User?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);
}