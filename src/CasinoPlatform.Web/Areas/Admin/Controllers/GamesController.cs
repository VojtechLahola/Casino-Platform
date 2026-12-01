using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>Konfigurace her (limity sázek, výhoda kasina, aktivace) – Admin + Manager.</summary>
public class GamesController : AdminControllerBase
{
    private readonly IGameCatalogService _games;

    public GamesController(IGameCatalogService games)
    {
        _games = games;
    }

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _games.GetAllAsync(ct));

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct) => View(await _games.GetForEditAsync(id, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, GameEditDto model, CancellationToken ct)
    {
        if (id != model.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(model);

        await _games.UpdateAsync(model, ct);
        TempData["Success"] = $"Hra {model.Name} byla upravena.";
        return RedirectToAction(nameof(Index));
    }
}
