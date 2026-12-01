using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Domain.Entities;

/// <summary>
/// Katalog her a jejich konfigurace (limity sázek, výhoda kasina). Spravuje manažer.
/// </summary>
public class Game
{
    public int Id { get; set; }

    public GameType Type { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal MinBet { get; set; } = 1m;

    public decimal MaxBet { get; set; } = 1000m;

    /// <summary>Výhoda kasina jako podíl (0.01 = 1 %).</summary>
    public decimal HouseEdge { get; set; } = 0.01m;

    public bool IsActive { get; set; } = true;

    public ICollection<GameLog> GameLogs { get; set; } = new List<GameLog>();

    public ICollection<ActiveGame> ActiveGames { get; set; } = new List<ActiveGame>();
}
