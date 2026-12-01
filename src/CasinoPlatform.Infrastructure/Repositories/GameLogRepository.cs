using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class GameLogRepository : Repository<GameLog>, IGameLogRepository
{
    public GameLogRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<(IReadOnlyList<GameLog> Items, int TotalCount)> GetPagedAsync(
        Guid? userId, GameType? gameType, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking()
            .Include(g => g.Game)
            .Include(g => g.User)
            .AsQueryable();

        if (userId.HasValue)
            query = query.Where(g => g.UserId == userId.Value);
        if (gameType.HasValue)
            query = query.Where(g => g.Game.Type == gameType.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(g => g.PlayedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }

    public async Task<(int Count, decimal Wagered, decimal PaidOut)> GetTotalsAsync(CancellationToken cancellationToken = default)
    {
        var totals = await DbSet.AsNoTracking()
            .GroupBy(_ => 1)
            .Select(g => new
            {
                Count = g.Count(),
                Wagered = g.Sum(x => x.BetAmount),
                PaidOut = g.Sum(x => x.Payout)
            })
            .FirstOrDefaultAsync(cancellationToken);

        return totals is null ? (0, 0m, 0m) : (totals.Count, totals.Wagered, totals.PaidOut);
    }

    public Task<GameLog?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return DbSet
            .Include(g => g.Game)
            .Include(g => g.User)
            .FirstOrDefaultAsync(g => g.Id == id, cancellationToken);
    }
}
