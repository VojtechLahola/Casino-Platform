using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Constants;
using CasinoPlatform.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>Historie všech her – prohlížení Admin + Manager, mazání jen Admin.</summary>
public class GameLogsController : AdminControllerBase
{
    private readonly IGameHistoryService _history;

    public GameLogsController(IGameHistoryService history)
    {
        _history = history;
    }

    public async Task<IActionResult> Index(GameType? game, Guid? userId, int page = 1, CancellationToken ct = default)
    {
        ViewBag.GameFilter = game;
        ViewBag.UserId = userId;
        return View(await _history.GetHistoryAsync(userId, game, page, 25, ct));
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct) => View(await _history.GetDetailAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = Roles.Admin)]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        await _history.DeleteAsync(id, ct);
        TempData["Success"] = "Záznam hry byl smazán.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Active(CancellationToken ct) => View(await _history.GetActiveGamesAsync(ct));
}
