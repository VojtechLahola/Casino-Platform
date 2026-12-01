namespace CasinoPlatform.Application.Interfaces;

/// <summary>Zdroj náhody pro hry (implementace v Infrastructure – kryptograficky bezpečný RNG).</summary>
public interface IRandomProvider
{
    /// <summary>Náhodné celé číslo v intervalu [minInclusive, maxExclusive).</summary>
    int Next(int minInclusive, int maxExclusive);

    /// <summary>Náhodně vybere <paramref name="count"/> různých čísel z [0, upperExclusive).</summary>
    IReadOnlyList<int> PickDistinct(int count, int upperExclusive);
}
