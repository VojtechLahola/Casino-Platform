using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;

namespace CasinoPlatform.Domain.Games;

/// <summary>
/// Kostka 1–100. Hráč volí cíl a směr (pod / nad). Násobitel se dopočítá z pravděpodobnosti výhry.
/// </summary>
public static class DiceRules
{
    public const int MinRoll = 1;
    public const int MaxRoll = 100;
    public const int MinTarget = 2;
    public const int MaxTarget = 98;

    public static void ValidateTarget(int target)
    {
        if (target < MinTarget || target > MaxTarget)
            throw new DomainException($"Cíl musí být v rozsahu {MinTarget}–{MaxTarget}.");
    }

    /// <summary>Pravděpodobnost výhry (0–1).</summary>
    public static decimal GetWinChance(int target, DiceDirection direction) => direction switch
    {
        DiceDirection.Under => (target - MinRoll) / 100m,
        DiceDirection.Over => (MaxRoll - target) / 100m,
        _ => throw new ArgumentOutOfRangeException(nameof(direction))
    };

    public static decimal GetMultiplier(int target, DiceDirection direction, decimal houseEdge)
    {
        ValidateTarget(target);
        var chance = GetWinChance(target, direction);
        return Math.Round((1m - houseEdge) / chance, 4);
    }

    public static bool IsWin(int roll, int target, DiceDirection direction) => direction switch
    {
        DiceDirection.Under => roll < target,
        DiceDirection.Over => roll > target,
        _ => false
    };
}
