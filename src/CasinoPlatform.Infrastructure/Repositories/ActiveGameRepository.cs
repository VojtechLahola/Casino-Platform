using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class ActiveGameRepository : Repository<ActiveGame>, IActiveGameRepository
{
    public ActiveGameRepository(ApplicationDbContext context) : base(context)
    {
    }

    public Task<ActiveGame?> GetInProgressAsync(Guid userId, GameType gameType, CancellationToken cancellationToken = default)
    {
        return DbSet
            .Include(a => a.Game)
            .Where(a => a.UserId == userId
                        && a.Game.Type == gameType
                        && a.Status == ActiveGameStatus.InProgress)
            .OrderByDescending(a => a.CreatedAt)
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActiveGame>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking()
            .Include(a => a.Game)
            .Include(a => a.User)
            .OrderByDescending(a => a.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
