using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class PromoCodeRepository : Repository<PromoCode>, IPromoCodeRepository
{
    public PromoCodeRepository(ApplicationDbContext context) : base(context)
    {
    }

    public override async Task<IReadOnlyList<PromoCode>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await DbSet.AsNoTracking().OrderByDescending(p => p.CreatedAt).ToListAsync(cancellationToken);
    }

    public Task<PromoCode?> GetByCodeAsync(string code, CancellationToken cancellationToken = default)
    {
        var normalized = code.Trim().ToUpperInvariant();
        return DbSet.FirstOrDefaultAsync(p => p.Code == normalized, cancellationToken);
    }

    public Task<bool> IsRedeemedByUserAsync(int promoCodeId, Guid userId, CancellationToken cancellationToken = default)
    {
        return Context.PromoCodeRedemptions
            .AnyAsync(r => r.PromoCodeId == promoCodeId && r.UserId == userId, cancellationToken);
    }
}
