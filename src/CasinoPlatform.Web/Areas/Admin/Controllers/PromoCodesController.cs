using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>CRUD promo kódů – Admin + Manager.</summary>
public class PromoCodesController : AdminControllerBase
{
    private readonly IPromoCodeService _codes;

    public PromoCodesController(IPromoCodeService codes)
    {
        _codes = codes;
    }

    public async Task<IActionResult> Index(CancellationToken ct) => View(await _codes.GetAllAsync(ct));

    [HttpGet]
    public IActionResult Create() => View(new PromoCodeEditDto { ValidUntil = DateTime.Today.AddMonths(1) });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(PromoCodeEditDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _codes.CreateAsync(model, ct);
        }
        catch (DomainException ex)
        {
            ModelState.AddModelError(nameof(model.Code), ex.Message);
            return View(model);
        }

        TempData["Success"] = "Promo kód byl vytvořen.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken ct) => View(await _codes.GetForEditAsync(id, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, PromoCodeEditDto model, CancellationToken ct)
    {
        if (id != model.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _codes.UpdateAsync(model, ct);
        }
        catch (DomainException ex) when (ex is not NotFoundException)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }

        TempData["Success"] = "Promo kód byl upraven.";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id, CancellationToken ct) => View(await _codes.GetForEditAsync(id, ct));

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id, CancellationToken ct)
    {
        await _codes.DeleteAsync(id, ct);
        TempData["Success"] = "Promo kód byl smazán.";
        return RedirectToAction(nameof(Index));
    }
}
