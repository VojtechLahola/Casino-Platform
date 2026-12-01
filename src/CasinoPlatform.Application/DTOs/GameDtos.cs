using System.ComponentModel.DataAnnotations;
using CasinoPlatform.Application.Validation;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Application.DTOs;

public record GameDto(
    int Id,
    GameType Type,
    string Name,
    string Description,
    decimal MinBet,
    decimal MaxBet,
    decimal HouseEdge,
    bool IsActive);

/// <summary>Úprava konfigurace hry (manažer / admin).</summary>
public class GameEditDto : IValidatableObject
{
    public int Id { get; set; }

    public GameType Type { get; set; }

    [Required(ErrorMessage = "Zadejte název.")]
    [StringLength(50, ErrorMessage = "Název může mít nejvýše 50 znaků.")]
    [Display(Name = "Název")]
    public string Name { get; set; } = string.Empty;

    [StringLength(500, ErrorMessage = "Popis může mít nejvýše 500 znaků.")]
    [Display(Name = "Popis")]
    public string Description { get; set; } = string.Empty;

    [Range(0.01, 1_000_000, ErrorMessage = "Minimální sázka musí být 0,01 – 1 000 000.")]
    [MaxDecimalPlaces(2)]
    [Display(Name = "Minimální sázka")]
    public decimal MinBet { get; set; }

    [Range(0.01, 1_000_000, ErrorMessage = "Maximální sázka musí být 0,01 – 1 000 000.")]
    [MaxDecimalPlaces(2)]
    [Display(Name = "Maximální sázka")]
    public decimal MaxBet { get; set; }

    [Range(0, 0.2, ErrorMessage = "Výhoda kasina musí být 0 – 0,2 (0–20 %).")]
    [MaxDecimalPlaces(4)]
    [Display(Name = "Výhoda kasina (podíl)")]
    public decimal HouseEdge { get; set; }

    [Display(Name = "Aktivní")]
    public bool IsActive { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (MaxBet < MinBet)
            yield return new ValidationResult("Maximální sázka nesmí být menší než minimální.", new[] { nameof(MaxBet) });
    }
}

public record GameLogDto(
    Guid Id,
    Guid UserId,
    string UserName,
    GameType GameType,
    string GameName,
    decimal BetAmount,
    decimal Multiplier,
    decimal Payout,
    string Outcome,
    DateTime PlayedAt)
{
    public bool IsWin => Payout > BetAmount;

    public decimal Profit => Payout - BetAmount;
}

public record ActiveGameDto(
    Guid Id,
    string UserName,
    string GameName,
    decimal BetAmount,
    int MineCount,
    decimal CurrentMultiplier,
    ActiveGameStatus Status,
    DateTime CreatedAt);
