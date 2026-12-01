namespace CasinoPlatform.Domain.Games;

public static class CoinFlipRules
{
    /// <summary>Férová hra by vyplácela 2x, výhoda kasina snižuje násobitel (např. 2.5 % → 1.95x).</summary>
    public static decimal GetMultiplier(decimal houseEdge) =>
        Math.Round(2m * (1m - houseEdge), 4);
}
