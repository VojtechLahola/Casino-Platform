using CasinoPlatform.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CasinoPlatform.Web.Areas.Admin.Controllers;

/// <summary>
/// Základ pro controllery administrace. Výchozí přístup: Admin + Manager.
/// Kritické části (uživatelé, nastavení) jsou omezeny jen na roli Admin přímo v controlleru.
/// </summary>
[Area("Admin")]
[Authorize(Roles = Roles.AdminOrManager)]
public abstract class AdminControllerBase : Controller
{
    protected void AddErrors(IEnumerable<string> errors)
    {
        foreach (var error in errors)
            ModelState.AddModelError(string.Empty, error);
    }
}
