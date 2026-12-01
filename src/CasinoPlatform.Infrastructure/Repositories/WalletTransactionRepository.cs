using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class WalletTransactionRepository : Repository<WalletTransaction>, IWalletTransactionRepository
{
    public WalletTransactionRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<(IReadOnlyList<WalletTransaction> Items, int TotalCount)> GetPagedAsync(
        Guid? userId, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = DbSet.AsNoTracking().Include(t => t.User).AsQueryable();

        if (userId.HasValue)
            query = query.Where(t => t.UserId == userId.Value);

        var total = await query.CountAsync(cancellationToken);
        var items = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        return (items, total);
    }
}
