using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Constants;
using CasinoPlatform.Web.Areas.Admin.Models;
using CasinoPlatform.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>Správa uživatelů – pouze Admin. Heslo (hash) se zde nedá měnit.</summary>
[Authorize(Roles = Roles.Admin)]
public class UsersController : AdminControllerBase
{
    private readonly IUserManagementService _users;
    private readonly IGameHistoryService _history;
    private readonly IWalletService _wallet;

    public UsersController(IUserManagementService users, IGameHistoryService history, IWalletService wallet)
    {
        _users = users;
        _history = history;
        _wallet = wallet;
    }

    public async Task<IActionResult> Index(string? search, CancellationToken ct)
    {
        ViewBag.Search = search;
        return View(await _users.GetUsersAsync(search, ct));
    }

    public async Task<IActionResult> Details(Guid id, CancellationToken ct)
    {
        var model = new UserDetailViewModel
        {
            User = await _users.GetUserAsync(id, ct),
            RecentGames = (await _history.GetHistoryAsync(id, null, 1, 10, ct)).Items,
            RecentTransactions = (await _wallet.GetTransactionsAsync(id, 1, 10, ct)).Items
        };
        return View(model);
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken ct) =>
        View(await _users.GetForEditAsync(id, ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, UserEditDto model, CancellationToken ct)
    {
        if (id != model.Id)
            return BadRequest();
        if (!ModelState.IsValid)
            return View(model);

        var result = await _users.UpdateAsync(model, User.GetUserId(), ct);
        if (!result.Succeeded)
        {
            AddErrors(result.Errors);
            return View(model);
        }

        TempData["Success"] = $"Uživatel {model.UserName} byl upraven.";
        return RedirectToAction(nameof(Details), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct) =>
        View(await _users.GetUserAsync(id, ct));

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken ct)
    {
        var result = await _users.DeleteAsync(id, User.GetUserId(), ct);
        if (result.Succeeded)
            TempData["Success"] = "Uživatel byl smazán.";
        else
            TempData["Error"] = string.Join(" ", result.Errors);
        return RedirectToAction(nameof(Index));
    }
}
