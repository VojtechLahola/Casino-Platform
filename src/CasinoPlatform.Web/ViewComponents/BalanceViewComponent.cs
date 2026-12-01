using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Web.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.ViewComponents;

/// <summary>Zůstatek přihlášeného uživatele v navigační liště.</summary>
public class BalanceViewComponent : ViewComponent
{
    private readonly IWalletService _wallet;

    public BalanceViewComponent(IWalletService wallet)
    {
        _wallet = wallet;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        if (UserClaimsPrincipal.Identity?.IsAuthenticated != true)
            return Content(string.Empty);

        var balance = await _wallet.GetBalanceAsync(UserClaimsPrincipal.GetUserId());
        return View(balance.Balance);
    }
}
