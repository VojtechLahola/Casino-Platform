using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Constants;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Games;
using CasinoPlatform.Web.Extensions;
using CasinoPlatform.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Controllers;

/// <summary>Hraní her. Hrát může každý přihlášený uživatel (primárně role Customer).</summary>
[Authorize]
public class GamesController : Controller
{
    private readonly IGameCatalogService _catalog;
    private readonly ICoinFlipService _coinFlip;
    private readonly IWheelService _wheel;
    private readonly IDiceService _dice;
    private readonly IMinesService _mines;

    public GamesController(
        IGameCatalogService catalog,
        ICoinFlipService coinFlip,
        IWheelService wheel,
        IDiceService dice,
        IMinesService mines)
    {
        _catalog = catalog;
        _coinFlip = coinFlip;
        _wheel = wheel;
        _dice = dice;
        _mines = mines;
    }

    // ---------- Coin Flip ----------

    [HttpGet]
    public async Task<IActionResult> CoinFlip(CancellationToken ct) =>
        View(await BuildCoinFlipAsync(new CoinFlipRequestDto(), null, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CoinFlip([Bind(Prefix = "Request")] CoinFlipRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(await BuildCoinFlipAsync(request, null, ct));

        var result = await _coinFlip.PlayAsync(User.GetUserId(), request, ct);
        return View(await BuildCoinFlipAsync(request, result, ct));
    }

    private async Task<CoinFlipViewModel> BuildCoinFlipAsync(CoinFlipRequestDto request, CoinFlipResultDto? result, CancellationToken ct)
    {
        var game = await _catalog.GetByTypeAsync(GameType.CoinFlip, ct);
        return new CoinFlipViewModel
        {
            Game = game,
            Request = request,
            Result = result,
            WinMultiplier = CoinFlipRules.GetMultiplier(game.HouseEdge)
        };
    }

    // ---------- Wheel of Fortune ----------

    [HttpGet]
    public async Task<IActionResult> Wheel(CancellationToken ct) =>
        View(await BuildWheelAsync(new WheelRequestDto(), null, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Wheel([Bind(Prefix = "Request")] WheelRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(await BuildWheelAsync(request, null, ct));

        var result = await _wheel.SpinAsync(User.GetUserId(), request, ct);
        return View(await BuildWheelAsync(request, result, ct));
    }

    private async Task<WheelViewModel> BuildWheelAsync(WheelRequestDto request, WheelResultDto? result, CancellationToken ct) => new()
    {
        Game = await _catalog.GetByTypeAsync(GameType.WheelOfFortune, ct),
        Request = request,
        Result = result,
        Segments = WheelRules.Segments
    };

    // ---------- Dice ----------

    [HttpGet]
    public async Task<IActionResult> Dice(CancellationToken ct) =>
        View(await BuildDiceAsync(new DiceRequestDto(), null, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Dice([Bind(Prefix = "Request")] DiceRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(await BuildDiceAsync(request, null, ct));

        var result = await _dice.RollAsync(User.GetUserId(), request, ct);
        return View(await BuildDiceAsync(request, result, ct));
    }

    private async Task<DiceViewModel> BuildDiceAsync(DiceRequestDto request, DiceResultDto? result, CancellationToken ct) => new()
    {
        Game = await _catalog.GetByTypeAsync(GameType.Dice, ct),
        Request = request,
        Result = result
    };

    // ---------- Mines ----------

    [HttpGet]
    public async Task<IActionResult> Mines(CancellationToken ct)
    {
        var state = await _mines.GetCurrentAsync(User.GetUserId(), ct);
        return View(await BuildMinesAsync(new MinesStartRequestDto(), state, ct));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MinesStart([Bind(Prefix = "Request")] MinesStartRequestDto request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(nameof(Mines), await BuildMinesAsync(request, null, ct));

        await _mines.StartAsync(User.GetUserId(), request, ct);
        return RedirectToAction(nameof(Mines));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MinesReveal(int position, CancellationToken ct)
    {
        var state = await _mines.RevealAsync(User.GetUserId(), position, ct);
        if (!state.IsFinished)
            return RedirectToAction(nameof(Mines));

        // Konec hry – zobrazíme výsledek včetně odhalených min
        return View(nameof(Mines), await BuildMinesAsync(new MinesStartRequestDto
        {
            BetAmount = state.BetAmount,
            MineCount = state.MineCount
        }, state, ct));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MinesCashOut(CancellationToken ct)
    {
        var state = await _mines.CashOutAsync(User.GetUserId(), ct);
        return View(nameof(Mines), await BuildMinesAsync(new MinesStartRequestDto
        {
            BetAmount = state.BetAmount,
            MineCount = state.MineCount
        }, state, ct));
    }

    private async Task<MinesViewModel> BuildMinesAsync(MinesStartRequestDto request, MinesStateDto? state, CancellationToken ct) => new()
    {
        Game = await _catalog.GetByTypeAsync(GameType.Mines, ct),
        Request = request,
        State = state
    };
}
