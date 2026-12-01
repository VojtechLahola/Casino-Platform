namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Propagační kód, který si hráč může uplatnit pro získání kreditů. Spravuje manažer.
/// </summary>
public class PromoCode
{
    public int Id { get; set; }

    public string Code { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public int MaxUses { get; set; }

    public int UsedCount { get; set; }

    public DateTime? ValidUntil { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PromoCodeRedemption> Redemptions { get; set; } = new List<PromoCodeRedemption>();

    public bool CanBeRedeemed(DateTime now) =>
        IsActive && UsedCount < MaxUses && (ValidUntil is null || ValidUntil >= now);
}
