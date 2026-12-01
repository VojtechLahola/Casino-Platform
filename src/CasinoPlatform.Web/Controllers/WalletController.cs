using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Web.Extensions;
using CasinoPlatform.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Controllers;

/// <summary>Peněženka přihlášeného hráče – zůstatek, vlastní transakce, uplatnění promo kódu.</summary>
[Authorize]
public class WalletController : Controller
{
    private readonly IWalletService _wallet;
    private readonly IPromoCodeService _promoCodes;

    public WalletController(IWalletService wallet, IPromoCodeService promoCodes)
    {
        _wallet = wallet;
        _promoCodes = promoCodes;
    }

    public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default) =>
        View(await BuildAsync(page, new RedeemPromoCodeDto(), ct));

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Redeem([Bind(Prefix = "Redeem")] RedeemPromoCodeDto model, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return View(nameof(Index), await BuildAsync(1, model, ct));

        var amount = await _promoCodes.RedeemAsync(User.GetUserId(), model.Code, ct);
        TempData["Success"] = $"Kód uplatněn, připsáno {amount:N2} kreditů.";
        return RedirectToAction(nameof(Index));
    }

    private async Task<WalletViewModel> BuildAsync(int page, RedeemPromoCodeDto redeem, CancellationToken ct)
    {
        var userId = User.GetUserId();
        return new WalletViewModel
        {
            Balance = (await _wallet.GetBalanceAsync(userId, ct)).Balance,
            Transactions = await _wallet.GetTransactionsAsync(userId, page, 15, ct),
            Redeem = redeem
        };
    }
}
