using System.ComponentModel.DataAnnotations;
using System.Globalization;

namespace CasinoPlatform.Application.Validation;

/// <summary>
/// Vlastní validační atribut: číslo smí mít nejvýše N desetinných míst (např. částky v kreditech na 2 místa).
/// Klientská validace je zaregistrována v prezentační vrstvě (adaptér + JS).
/// </summary>
[AttributeUsage(AttributeTargets.Property | AttributeTargets.Field | AttributeTargets.Parameter)]
public sealed class MaxDecimalPlacesAttribute : ValidationAttribute
{
    public MaxDecimalPlacesAttribute(int decimalPlaces)
    {
        if (decimalPlaces < 0)
            throw new ArgumentOutOfRangeException(nameof(decimalPlaces));

        DecimalPlaces = decimalPlaces;
        ErrorMessage = "Pole {0} smí mít nejvýše {1} desetinná místa.";
    }

    public int DecimalPlaces { get; }

    public override bool IsValid(object? value)
    {
        if (value is null)
            return true; // povinnost řeší [Required]

        decimal number;
        try
        {
            number = Convert.ToDecimal(value, CultureInfo.InvariantCulture);
        }
        catch (Exception ex) when (ex is FormatException or InvalidCastException or OverflowException)
        {
            return false;
        }

        var scaled = number * (decimal)Math.Pow(10, DecimalPlaces);
        return scaled == decimal.Truncate(scaled);
    }

    public override string FormatErrorMessage(string name) =>
        string.Format(CultureInfo.CurrentCulture, ErrorMessageString, name, DecimalPlaces);
}
