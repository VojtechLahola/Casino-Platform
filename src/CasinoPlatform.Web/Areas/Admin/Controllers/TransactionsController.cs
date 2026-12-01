using CasinoPlatform.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>Přehled všech pohybů na účtech hráčů – Admin + Manager.</summary>
public class TransactionsController : AdminControllerBase
{
    private readonly IWalletService _wallet;

    public TransactionsController(IWalletService wallet)
    {
        _wallet = wallet;
    }

    public async Task<IActionResult> Index(Guid? userId, int page = 1, CancellationToken ct = default)
    {
        ViewBag.UserId = userId;
        return View(await _wallet.GetTransactionsAsync(userId, page, 25, ct));
    }
}
