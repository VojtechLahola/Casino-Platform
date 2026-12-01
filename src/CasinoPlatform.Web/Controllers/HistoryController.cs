using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Controllers;

/// <summary>Historie her přihlášeného hráče (vidí jen své vlastní hry).</summary>
[Authorize]
public class HistoryController : Controller
{
    private readonly IGameHistoryService _history;

    public HistoryController(IGameHistoryService history)
    {
        _history = history;
    }

    public async Task<IActionResult> Index(GameType? game, int page = 1, CancellationToken ct = default)
    {
        ViewBag.GameFilter = game;
        return View(await _history.GetHistoryAsync(User.GetUserId(), game, page, 20, ct));
    }
}
