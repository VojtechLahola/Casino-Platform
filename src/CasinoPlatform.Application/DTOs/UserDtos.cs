using System.ComponentModel.DataAnnotations;
using CasinoPlatform.Application.Validation;

namespace CasinoPlatform.Application.DTOs;

public record UserDto(
    Guid Id,
    string UserName,
    string Email,
    decimal Balance,
    DateTime CreatedAt,
    bool IsLockedOut,
    IReadOnlyList<string> Roles);

/// <summary>Editace uživatele administrátorem. Záměrně neobsahuje heslo ani jeho hash.</summary>
public class UserEditDto
{
    public Guid Id { get; set; }

    [Required(ErrorMessage = "Zadejte uživatelské jméno.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Uživatelské jméno musí mít 3–30 znaků.")]
    [RegularExpression("^[a-zA-Z0-9_.-]+$", ErrorMessage = "Povolená jsou jen písmena bez diakritiky, číslice a znaky _ . -")]
    [Display(Name = "Uživatelské jméno")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte e-mail.")]
    [EmailAddress(ErrorMessage = "Neplatný e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte zůstatek.")]
    [Range(0, 100_000_000, ErrorMessage = "Zůstatek musí být 0 – 100 000 000.")]
    [MaxDecimalPlaces(2)]
    [Display(Name = "Zůstatek")]
    public decimal Balance { get; set; }

    [Required(ErrorMessage = "Vyberte roli.")]
    [Display(Name = "Role")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "Účet zablokován")]
    public bool IsLockedOut { get; set; }
}

public record BalanceDto(Guid UserId, decimal Balance);
