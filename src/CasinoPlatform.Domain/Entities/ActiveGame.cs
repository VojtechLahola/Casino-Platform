using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Rozehraná stavová hra (Mines). Stav herní plochy je uložen jako JSON.
/// </summary>
public class ActiveGame
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }

    public int GameId { get; set; }

    public decimal BetAmount { get; set; }

    public int MineCount { get; set; }

    /// <summary>Serializovaný stav (pozice min, odkrytá pole).</summary>
    public string GameState { get; set; } = string.Empty;

    public decimal CurrentMultiplier { get; set; } = 1m;

    public ActiveGameStatus Status { get; set; } = ActiveGameStatus.InProgress;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? FinishedAt { get; set; }

    public User User { get; set; } = null!;

    public Game Game { get; set; } = null!;
}
