using CasinoPlatform.Domain.Entities;

namespace CasinoPlatform.Domain.Interfaces;

public interface ISettingsRepository
{
    /// <summary>Vrátí (sledovanou) jedinou instanci nastavení, případně ji vytvoří s výchozími hodnotami.</summary>
    Task<CasinoSettings> GetAsync(CancellationToken cancellationToken = default);
}
