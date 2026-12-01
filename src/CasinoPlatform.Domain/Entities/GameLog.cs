namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Záznam o jedné odehrané hře (historie).
/// </summary>
public class GameLog
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public int GameId { get; set; }

    public decimal BetAmount { get; set; }

    /// <summary>Výherní násobitel (0 v případě prohry).</summary>
    public decimal Multiplier { get; set; }

    public decimal Payout { get; set; }

    /// <summary>Textový popis výsledku, např. "Padlo 37 (pod 50)".</summary>
    public string Outcome { get; set; } = string.Empty;

    public DateTime PlayedAt { get; set; } = DateTime.UtcNow;

    public bool IsWin => Payout > BetAmount;

    public decimal Profit => Payout - BetAmount;

    public User User { get; set; } = null!;

    public Game Game { get; set; } = null!;
}
