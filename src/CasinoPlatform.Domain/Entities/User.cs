using CasinoPlatform.Domain.Exceptions;
using Microsoft.AspNetCore.Identity;

namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Hráč / uživatel kasina. Přihlašovací údaje (UserName, Email, PasswordHash) přebírá z ASP.NET Identity.
/// </summary>
public class User : IdentityUser<Guid>
{
    public decimal Balance { get; private set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public bool WelcomeBonusClaimed { get; set; }

    public ICollection<GameLog> GameLogs { get; set; } = new List<GameLog>();

    public ICollection<ActiveGame> ActiveGames { get; set; } = new List<ActiveGame>();

    public ICollection<WalletTransaction> Transactions { get; set; } = new List<WalletTransaction>();

    public ICollection<PromoCodeRedemption> PromoCodeRedemptions { get; set; } = new List<PromoCodeRedemption>();

    /// <summary>Odečte částku ze zůstatku (sázka). Vyhodí výjimku při nedostatku prostředků.</summary>
    public void Debit(decimal amount)
    {
        if (amount <= 0)
            throw new DomainException("Částka musí být kladná.");
        if (Balance < amount)
            throw new InsufficientFundsException(Balance, amount);

        Balance -= amount;
    }

    /// <summary>Připíše částku na účet (výhra, bonus).</summary>
    public void Credit(decimal amount)
    {
        if (amount < 0)
            throw new DomainException("Částka nesmí být záporná.");

        Balance += amount;
    }

    /// <summary>Ruční úprava zůstatku administrátorem.</summary>
    public void SetBalance(decimal newBalance)
    {
        if (newBalance < 0)
            throw new DomainException("Zůstatek nesmí být záporný.");

        Balance = newBalance;
    }
}
