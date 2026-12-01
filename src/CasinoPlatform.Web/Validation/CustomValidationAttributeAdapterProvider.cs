using System.ComponentModel.DataAnnotations;
using CasinoPlatform.Application.Validation;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.Extensions.Localization;

namespace CasinoPlatform.Web.Validation;

/// <summary>Napojí vlastní validační atributy na jejich klientské adaptéry.</summary>
public class CustomValidationAttributeAdapterProvider : IValidationAttributeAdapterProvider
{
    private readonly ValidationAttributeAdapterProvider _baseProvider = new();

    public IAttributeAdapter? GetAttributeAdapter(ValidationAttribute attribute, IStringLocalizer? stringLocalizer) =>
        attribute switch
        {
            MaxDecimalPlacesAttribute a => new MaxDecimalPlacesAttributeAdapter(a, stringLocalizer),
            FutureDateAttribute a => new FutureDateAttributeAdapter(a, stringLocalizer),
            _ => _baseProvider.GetAttributeAdapter(attribute, stringLocalizer)
        };
}
