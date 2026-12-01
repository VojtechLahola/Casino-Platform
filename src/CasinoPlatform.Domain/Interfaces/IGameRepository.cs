using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Domain.Interfaces;

public interface IGameRepository : IRepository<Game>
{
    Task<Game?> GetByTypeAsync(GameType type, CancellationToken cancellationToken = default);
}
