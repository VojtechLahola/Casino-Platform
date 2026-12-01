using System.ComponentModel.DataAnnotations;

namespace CasinoPlatform.Application.Validation;

/// <summary>
/// Vlastní validační atribut: datum musí ležet v budoucnosti (např. platnost promo kódu).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class FutureDateAttribute : ValidationAttribute
{
    public FutureDateAttribute()
    {
        ErrorMessage = "Pole {0} musí obsahovat datum v budoucnosti.";
    }

    public override bool IsValid(object? value) => value switch
    {
        null => true,
        DateTime date => date > DateTime.Now,
        DateOnly date => date > DateOnly.FromDateTime(DateTime.Now),
        _ => false
    };
}
