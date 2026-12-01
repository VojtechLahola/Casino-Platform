using CasinoPlatform.Domain.Entities;

namespace CasinoPlatform.Domain.Interfaces;

public interface IPromoCodeRepository : IRepository<PromoCode>
{
    Task<PromoCode?> GetByCodeAsync(string code, CancellationToken cancellationToken = default);

    Task<bool> IsRedeemedByUserAsync(int promoCodeId, Guid userId, CancellationToken cancellationToken = default);
}
