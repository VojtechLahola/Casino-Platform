using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Application.Interfaces;

public interface IGameHistoryService
{
    Task<PagedResult<GameLogDto>> GetHistoryAsync(Guid? userId, GameType? gameType, int page, int pageSize = 20, CancellationToken cancellationToken = default);

    Task<GameLogDto> GetDetailAsync(Guid id, CancellationToken cancellationToken = default);

    Task DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ActiveGameDto>> GetActiveGamesAsync(CancellationToken cancellationToken = default);
}
