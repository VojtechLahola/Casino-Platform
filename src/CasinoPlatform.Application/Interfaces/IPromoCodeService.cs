using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

public interface IPromoCodeService
{
    Task<IReadOnlyList<PromoCodeDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<PromoCodeEditDto> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    Task<int> CreateAsync(PromoCodeEditDto dto, CancellationToken cancellationToken = default);

    Task UpdateAsync(PromoCodeEditDto dto, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>Uplatnění kódu hráčem. Vrací připsanou částku.</summary>
    Task<decimal> RedeemAsync(Guid userId, string code, CancellationToken cancellationToken = default);
}
