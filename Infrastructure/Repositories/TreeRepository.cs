using Domain.Entities;
using Domain.Repositories;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class TreeRepository(AppDbContext context) : BaseRepository<Tree>(context), ITreeRepository
{
    public async Task<Tree?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(t => t.Nodes)
            .FirstOrDefaultAsync(t => t.Name == name, cancellationToken);
    }
}