using CasinoPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

public class DashboardController : AdminControllerBase
{
    private readonly IStatisticsService _statistics;

    public DashboardController(IStatisticsService statistics)
    {
        _statistics = statistics;
    }

    public async Task<IActionResult> Index(CancellationToken ct) =>
        View(await _statistics.GetDashboardAsync(ct));
}
