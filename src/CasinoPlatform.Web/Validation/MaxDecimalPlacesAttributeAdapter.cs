using CasinoPlatform.Application.Validation;
using Microsoft.AspNetCore.Mvc.DataAnnotations;
using Microsoft.AspNetCore.Mvc.ModelBinding.Validation;
using Microsoft.Extensions.Localization;

namespace CasinoPlatform.Web.Validation;

/// <summary>Klientská část validace <see cref="MaxDecimalPlacesAttribute"/> (data-val-maxdecimals).</summary>
public class MaxDecimalPlacesAttributeAdapter : AttributeAdapterBase<MaxDecimalPlacesAttribute>
{
    public MaxDecimalPlacesAttributeAdapter(MaxDecimalPlacesAttribute attribute, IStringLocalizer? stringLocalizer)
        : base(attribute, stringLocalizer)
    {
    }

    public override void AddValidation(ClientModelValidationContext context)
    {
        MergeAttribute(context.Attributes, "data-val", "true");
        MergeAttribute(context.Attributes, "data-val-maxdecimals", GetErrorMessage(context));
        MergeAttribute(context.Attributes, "data-val-maxdecimals-places", Attribute.DecimalPlaces.ToString());
    }

    public override string GetErrorMessage(ModelValidationContextBase validationContext) =>
        Attribute.FormatErrorMessage(validationContext.ModelMetadata.GetDisplayName());
}
