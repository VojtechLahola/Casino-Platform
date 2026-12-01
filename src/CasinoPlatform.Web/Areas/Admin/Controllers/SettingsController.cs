using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>Globální nastavení aplikace – pouze Admin.</summary>
[Authorize(Roles = Roles.Admin)]
public class SettingsController : AdminControllerBase
{
    private readonly ISettingsService _settings;

    public SettingsController(ISettingsService settings)
    {
        _settings = settings;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken ct) => View(await _settings.GetAsync(ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(SettingsDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _settings.UpdateAsync(model, ct);
        TempData["Success"] = "Nastavení bylo uloženo.";
        return RedirectToAction(nameof(Index));
    }
}
