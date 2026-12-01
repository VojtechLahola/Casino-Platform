using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class GameHistoryService : IGameHistoryService
{
    private readonly IGameLogRepository _logs;
    private readonly IActiveGameRepository _activeGames;
    private readonly IUnitOfWork _unitOfWork;

    public GameHistoryService(IGameLogRepository logs, IActiveGameRepository activeGames, IUnitOfWork unitOfWork)
    {
        _logs = logs;
        _activeGames = activeGames;
        _unitOfWork = unitOfWork;
    }

    public async Task<PagedResult<GameLogDto>> GetHistoryAsync(
        Guid? userId, GameType? gameType, int page, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        var (items, total) = await _logs.GetPagedAsync(userId, gameType, page, pageSize, cancellationToken);
        return new PagedResult<GameLogDto>(items.Select(l => l.ToDto()).ToList(), total, page, pageSize);
    }

    public async Task<GameLogDto> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var log = await _logs.GetWithDetailsAsync(id, cancellationToken)
                  ?? throw new NotFoundException("Záznam hry", id);
        return log.ToDto();
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var log = await _logs.GetByIdAsync(id, cancellationToken)
                  ?? throw new NotFoundException("Záznam hry", id);
        _logs.Delete(log);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<ActiveGameDto>> GetActiveGamesAsync(CancellationToken cancellationToken = default)
    {
        var games = await _activeGames.GetAllWithDetailsAsync(cancellationToken);
        return games.Select(g => g.ToDto()).ToList();
    }
}
