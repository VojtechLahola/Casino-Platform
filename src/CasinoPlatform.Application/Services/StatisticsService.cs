using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class StatisticsService : IStatisticsService
{
    private readonly IUserRepository _users;
    private readonly IGameLogRepository _logs;
    private readonly IPromoCodeRepository _codes;
    private readonly IActiveGameRepository _activeGames;

    public StatisticsService(IUserRepository users, IGameLogRepository logs, IPromoCodeRepository codes, IActiveGameRepository activeGames)
    {
        _users = users;
        _logs = logs;
        _codes = codes;
        _activeGames = activeGames;
    }

    public async Task<DashboardStatsDto> GetDashboardAsync(CancellationToken cancellationToken = default)
    {
        var userCount = await _users.CountAsync(null, cancellationToken);
        var (count, wagered, paidOut) = await _logs.GetTotalsAsync(cancellationToken);
        var activeCodes = await _codes.CountAsync(c => c.IsActive, cancellationToken);
        var inProgress = await _activeGames.CountAsync(a => a.Status == ActiveGameStatus.InProgress, cancellationToken);

        return new DashboardStatsDto(userCount, count, wagered, paidOut, activeCodes, inProgress);
    }
}
