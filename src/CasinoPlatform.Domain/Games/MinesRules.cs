using CasinoPlatform.Domain.Exceptions;

namespace CasinoPlatform.Domain.Games;

public static class MinesRules
{
    public const int GridSize = 25;
    public const int MinMines = 1;
    public const int MaxMines = 24;

    public static void ValidateMineCount(int mineCount)
    {
        if (mineCount < MinMines || mineCount > MaxMines)
            throw new DomainException($"Počet min musí být v rozsahu {MinMines}–{MaxMines}.");
    }

    /// <summary>
    /// Násobitel po <paramref name="revealedSafe"/> bezpečných odkrytích:
    /// (1 - edge) * Π (25 - i) / (25 - miny - i).
    /// </summary>
    public static decimal GetMultiplier(int mineCount, int revealedSafe, decimal houseEdge)
    {
        ValidateMineCount(mineCount);
        if (revealedSafe <= 0)
            return 1m;

        decimal multiplier = 1m;
        for (var i = 0; i < revealedSafe; i++)
            multiplier *= (decimal)(GridSize - i) / (GridSize - mineCount - i);

        return Math.Round(multiplier * (1m - houseEdge), 4);
    }
}
