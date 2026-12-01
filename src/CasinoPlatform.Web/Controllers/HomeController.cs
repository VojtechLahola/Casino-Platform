using System.Diagnostics;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Web.Extensions;
using CasinoPlatform.Web.Models;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Controllers;

public class HomeController : Controller
{
    private readonly IGameCatalogService _games;
    private readonly IGameHistoryService _history;
    private readonly IWalletService _wallet;

    public HomeController(IGameCatalogService games, IGameHistoryService history, IWalletService wallet)
    {
        _games = games;
        _history = history;
        _wallet = wallet;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var model = new LobbyViewModel
        {
            Games = await _games.GetAllAsync(ct),
            RecentGames = (await _history.GetHistoryAsync(null, null, 1, 8, ct)).Items,
            Balance = User.Identity?.IsAuthenticated == true
                ? (await _wallet.GetBalanceAsync(User.GetUserId(), ct)).Balance
                : null
        };
        return View(model);
    }

    public IActionResult Rules() => View();

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error() =>
        View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
}
