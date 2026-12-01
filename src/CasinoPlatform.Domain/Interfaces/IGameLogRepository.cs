using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Domain.Interfaces;

public interface IGameLogRepository : IRepository<GameLog>
{
    /// <summary>Stránkovaná historie her (volitelně jen pro jednoho hráče / jednu hru), nejnovější první.</summary>
    Task<(IReadOnlyList<GameLog> Items, int TotalCount)> GetPagedAsync(
        Guid? userId, GameType? gameType, int page, int pageSize, CancellationToken cancellationToken = default);

    /// <summary>Souhrnné statistiky: počet her, celkem vsazeno, celkem vyplaceno.</summary>
    Task<(int Count, decimal Wagered, decimal PaidOut)> GetTotalsAsync(CancellationToken cancellationToken = default);

    Task<GameLog?> GetWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
}
