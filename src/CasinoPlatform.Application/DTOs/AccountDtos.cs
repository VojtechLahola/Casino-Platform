using System.ComponentModel.DataAnnotations;

namespace CasinoPlatform.Application.DTOs;

public class RegisterDto
{
    [Required(ErrorMessage = "Zadejte uživatelské jméno.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Uživatelské jméno musí mít 3–30 znaků.")]
    [RegularExpression("^[a-zA-Z0-9_.-]+$", ErrorMessage = "Povolená jsou jen písmena bez diakritiky, číslice a znaky _ . -")]
    [Display(Name = "Uživatelské jméno")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte e-mail.")]
    [EmailAddress(ErrorMessage = "Neplatný e-mail.")]
    [Display(Name = "E-mail")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte heslo.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Heslo musí mít alespoň 6 znaků.")]
    [DataType(DataType.Password)]
    [Display(Name = "Heslo")]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Potvrďte heslo.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Hesla se neshodují.")]
    [Display(Name = "Potvrzení hesla")]
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class LoginDto
{
    [Required(ErrorMessage = "Zadejte uživatelské jméno.")]
    [Display(Name = "Uživatelské jméno")]
    public string UserName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Zadejte heslo.")]
    [DataType(DataType.Password)]
    [Display(Name = "Heslo")]
    public string Password { get; set; } = string.Empty;

    [Display(Name = "Zapamatovat si mě")]
    public bool RememberMe { get; set; }
}

public record LoginResultDto(bool Succeeded, bool IsLockedOut, string? Error = null);
