namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Vazba "hráč uplatnil promo kód" (každý kód lze jedním hráčem uplatnit jen jednou).
/// </summary>
public class PromoCodeRedemption
{
    public int Id { get; set; }

    public int PromoCodeId { get; set; }

    public Guid UserId { get; set; }

    public DateTime RedeemedAt { get; set; } = DateTime.UtcNow;

    public PromoCode PromoCode { get; set; } = null!;

    public User User { get; set; } = null!;
}
