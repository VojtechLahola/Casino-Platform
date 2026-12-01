using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class GameRepository : Repository<Game>, IGameRepository
{
    public GameRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<Game>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking().OrderBy(g => g.Id).ToListAsync(cancellationToken);
    }

    public Task<Game?> GetByTypeAsync(GameType type, CancellationToken cancellationToken = default)
    {
        return DbSet.FirstOrDefaultAsync(g => g.Type == type, cancellationToken);
    }
}
