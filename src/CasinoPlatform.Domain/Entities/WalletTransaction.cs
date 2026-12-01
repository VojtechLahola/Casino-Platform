using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Pohyb na herním účtu hráče (sázka, výhra, bonus, promo kód, úprava adminem).
/// </summary>
public class WalletTransaction
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public TransactionType Type { get; set; }

    /// <summary>Kladná hodnota = připsání, záporná = odečtení.</summary>
    public decimal Amount { get; set; }

    public decimal BalanceAfter { get; set; }

    public string Description { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid? GameLogId { get; set; }

    public User User { get; set; } = null!;

    public GameLog? GameLog { get; set; }
}
