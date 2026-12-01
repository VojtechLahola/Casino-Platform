using System.ComponentModel.DataAnnotations;
using CasinoPlatform.Application.Validation;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Application.DTOs;

public abstract class BetRequestDto
{
    [Required(ErrorMessage = "Zadejte výši sázky.")]
    [Range(0.01, 1_000_000, ErrorMessage = "Sázka musí být kladná.")]
    [MaxDecimalPlaces(2)]
    [Display(Name = "Sázka")]
    public decimal BetAmount { get; set; } = 10m;
}

public class CoinFlipRequestDto : BetRequestDto
{
    [Required(ErrorMessage = "Zvolte stranu mince.")]
    [EnumDataType(typeof(CoinSide), ErrorMessage = "Neplatná strana mince.")]
    [Display(Name = "Strana")]
    public CoinSide Choice { get; set; } = CoinSide.Heads;
}

public class WheelRequestDto : BetRequestDto
{
}

public class DiceRequestDto : BetRequestDto
{
    [Required(ErrorMessage = "Zadejte cíl.")]
    [Range(2, 98, ErrorMessage = "Cíl musí být v rozsahu 2–98.")]
    [Display(Name = "Cíl")]
    public int Target { get; set; } = 50;

    [EnumDataType(typeof(DiceDirection), ErrorMessage = "Neplatný směr.")]
    [Display(Name = "Směr")]
    public DiceDirection Direction { get; set; } = DiceDirection.Under;
}

public class MinesStartRequestDto : BetRequestDto
{
    [Required(ErrorMessage = "Zadejte počet min.")]
    [Range(1, 24, ErrorMessage = "Počet min musí být 1–24.")]
    [Display(Name = "Počet min")]
    public int MineCount { get; set; } = 3;
}

/// <summary>Společný výsledek jednorázové hry.</summary>
public record GameResultDto(
    GameType GameType,
    decimal BetAmount,
    decimal Multiplier,
    decimal Payout,
    string Outcome,
    decimal NewBalance)
{
    public bool IsWin => Payout > 0;
}

public record CoinFlipResultDto(GameResultDto Result, CoinSide Choice, CoinSide Landed);

public record WheelResultDto(GameResultDto Result, int SegmentIndex, IReadOnlyList<decimal> Segments);

public record DiceResultDto(GameResultDto Result, int Roll, int Target, DiceDirection Direction, decimal WinChance);

/// <summary>Stav hry Mines pro zobrazení. Pozice min jsou odhaleny jen po skončení hry.</summary>
public record MinesStateDto(
    Guid GameId,
    decimal BetAmount,
    int MineCount,
    decimal CurrentMultiplier,
    decimal PotentialPayout,
    IReadOnlyList<int> RevealedPositions,
    IReadOnlyList<int> MinePositions,
    ActiveGameStatus Status,
    int? HitMinePosition,
    decimal NewBalance)
{
    public bool IsFinished => Status != ActiveGameStatus.InProgress;
}
