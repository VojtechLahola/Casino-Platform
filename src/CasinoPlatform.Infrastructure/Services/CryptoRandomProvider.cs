using System.Security.Cryptography;
using CasinoPlatform.Application.Interfaces;

namespace CasinoPlatform.Infrastructure.Services;

/// <summary>Kryptograficky bezpečný generátor náhodných čísel (nelze předpovědět výsledek hry).</summary>
public class CryptoRandomProvider : IRandomProvider
{
    public int Next(int minInclusive, int maxExclusive) =>
        RandomNumberGenerator.GetInt32(minInclusive, maxExclusive);

    public IReadOnlyList<int> PickDistinct(int count, int upperExclusive)
    {
        if (count < 0 || count > upperExclusive)
            throw new ArgumentOutOfRangeException(nameof(count));

        // Fisher–Yates shuffle
        var pool = Enumerable.Range(0, upperExclusive).ToArray();
        for (var i = pool.Length - 1; i > 0; i--)
        {
            var j = RandomNumberGenerator.GetInt32(0, i + 1);
            (pool[i], pool[j]) = (pool[j], pool[i]);
        }

        return pool.Take(count).ToArray();
    }
}
