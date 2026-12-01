using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

public interface IStatisticsService
{
    Task<DashboardStatsDto> GetDashboardAsync(CancellationToken cancellationToken = default);
}
