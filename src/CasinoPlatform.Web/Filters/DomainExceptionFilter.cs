using CasinoPlatform.Domain.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.ViewFeatures;

namespace CasinoPlatform.Web.Filters;

/// <summary>
/// Zachytí porušení business pravidel z aplikační vrstvy a zobrazí je uživateli jako hlášku
/// (místo chybové stránky). NotFoundException → 404.
/// </summary>
public class DomainExceptionFilter : IExceptionFilter
{
    private readonly ITempDataDictionaryFactory _tempDataFactory;

    public DomainExceptionFilter(ITempDataDictionaryFactory tempDataFactory)
    {
        _tempDataFactory = tempDataFactory;
    }

    public void OnException(ExceptionContext context)
    {
        if (context.Exception is NotFoundException)
        {
            context.Result = new NotFoundResult();
            context.ExceptionHandled = true;
            return;
        }

        if (context.Exception is not DomainException ex)
            return;

        var tempData = _tempDataFactory.GetTempData(context.HttpContext);
        tempData["Error"] = ex.Message;

        var referer = context.HttpContext.Request.Headers.Referer.ToString();
        context.Result = string.IsNullOrEmpty(referer)
            ? new RedirectToActionResult("Index", "Home", new { area = "" })
            : new RedirectResult(referer);
        context.ExceptionHandled = true;
    }
}
