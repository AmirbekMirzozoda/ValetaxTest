using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class NodeRepository(AppDbContext context) : BaseRepository<Node>(context), INodeRepository
{
    public async Task<Node?> GetByNameAsync(long? parentId, string name, CancellationToken cancellationToken = default)
    {
        return await DbSet.FirstOrDefaultAsync(n => n.ParentId == parentId && n.Name == name, cancellationToken);
    }
}