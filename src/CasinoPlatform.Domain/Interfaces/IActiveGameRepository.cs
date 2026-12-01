using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Domain.Interfaces;

public interface IActiveGameRepository : IRepository<ActiveGame>
{
    Task<ActiveGame?> GetInProgressAsync(Guid userId, GameType gameType, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActiveGame>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
}
