namespace CasinoPlatform.Domain.Games;

public static class WheelRules
{
    /// <summary>Segmenty kola štěstí (násobitele). Očekávaná hodnota = 0.87 sázky.</summary>
    public static readonly IReadOnlyList<decimal> Segments = new[]
    {
        0m, 1.5m, 0m, 2m, 0.5m, 0m, 1.2m, 0m, 3m, 0.5m
    };

    public static int SegmentCount => Segments.Count;

    public static decimal GetMultiplier(int segmentIndex)
    {
        if (segmentIndex < 0 || segmentIndex >= Segments.Count)
            throw new ArgumentOutOfRangeException(nameof(segmentIndex));

        return Segments[segmentIndex];
    }
}
