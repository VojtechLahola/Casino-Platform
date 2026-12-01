using CasinoPlatform.Application.Validation;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;

namespace CasinoPlatform.Web.Validation;

/// <summary>Klientská část validace <see cref="FutureDateAttribute"/> (data-val-futuredate).</summary>
public class FutureDateAttributeAdapter : AttributeAdapterBase<FutureDateAttribute>
{
    public FutureDateAttributeAdapter(FutureDateAttribute attribute, IStringLocalizer? stringLocalizer)
        : base(attribute, stringLocalizer)
    {
    }

    public override void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-futuredate", GetErrorMessage(context));
    }

    public override string GetErrorMessage(ModelValidationContextBase validationContext) =>
        Attribute.FormatErrorMessage(validationContext.ModelMetadata.GetDisplayName());
}
