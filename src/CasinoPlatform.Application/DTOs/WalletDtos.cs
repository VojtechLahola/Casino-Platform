using System.ComponentModel.DataAnnotations;
using CasinoPlatform.Application.Validation;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Application.DTOs;

public record WalletTransactionDto(
    Guid Id,
    Guid UserId,
    string UserName,
    TransactionType Type,
    decimal Amount,
    decimal BalanceAfter,
    string Description,
    DateTime CreatedAt);

public record PromoCodeDto(
    int Id,
    string Code,
    decimal Amount,
    int MaxUses,
    int UsedCount,
    DateTime? ValidUntil,
    bool IsActive,
    DateTime CreatedAt);

public class PromoCodeEditDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Zadejte kód.")]
    [StringLength(30, MinimumLength = 3, ErrorMessage = "Kód musí mít 3–30 znaků.")]
    [RegularExpression("^[A-Za-z0-9_-]+$", ErrorMessage = "Kód smí obsahovat jen písmena, číslice, _ a -.")]
    [Display(Name = "Kód")]
    public string Code { get; set; } = string.Empty;

    [Range(0.01, 1_000_000, ErrorMessage = "Částka musí být 0,01 – 1 000 000.")]
    [MaxDecimalPlaces(2)]
    [Display(Name = "Částka")]
    public decimal Amount { get; set; } = 100m;

    [Range(1, 1_000_000, ErrorMessage = "Počet použití musí být alespoň 1.")]
    [Display(Name = "Max. počet použití")]
    public int MaxUses { get; set; } = 100;

    [FutureDate]
    [DataType(DataType.Date)]
    [Display(Name = "Platný do")]
    public DateTime? ValidUntil { get; set; }

    [Display(Name = "Aktivní")]
    public bool IsActive { get; set; } = true;
}

public class RedeemPromoCodeDto
{
    [Required(ErrorMessage = "Zadejte promo kód.")]
    [StringLength(30, ErrorMessage = "Kód je příliš dlouhý.")]
    [Display(Name = "Promo kód")]
    public string Code { get; set; } = string.Empty;
}

public class SettingsDto
{
    [Required(ErrorMessage = "Zadejte název kasina.")]
    [StringLength(100)]
    [Display(Name = "Název kasina")]
    public string CasinoName { get; set; } = string.Empty;

    [Range(0, 1_000_000, ErrorMessage = "Uvítací bonus musí být 0 – 1 000 000.")]
    [MaxDecimalPlaces(2)]
    [Display(Name = "Uvítací bonus")]
    public decimal WelcomeBonus { get; set; }

    [Display(Name = "Registrace povoleny")]
    public bool RegistrationEnabled { get; set; }

    [Display(Name = "Režim údržby (hry nedostupné)")]
    public bool MaintenanceMode { get; set; }
}

public record DashboardStatsDto(
    int UserCount,
    int GamesPlayed,
    decimal TotalWagered,
    decimal TotalPaidOut,
    int ActivePromoCodes,
    int GamesInProgress)
{
    public decimal HouseProfit => TotalWagered - TotalPaidOut;
}
