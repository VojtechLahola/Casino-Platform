using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Games;

namespace CasinoPlatform.Application.Services.Games;

/// <summary>Diagram 3 – Dice (Kostky 1–100).</summary>
public class DiceService : GamePlayServiceBase, IDiceService
{
    public DiceService(GameServiceDependencies deps) : base(deps)
    {
    }

    public async Task<DiceResultDto> RollAsync(Guid userId, DiceRequestDto request, CancellationToken cancellationToken = default)
    {
        DiceRules.ValidateTarget(request.Target);
        var (user, game) = await ValidateAndDebitAsync(userId, GameType.Dice, request.BetAmount, cancellationToken);

        // RNG: číslo 1–100
        var roll = Random.Next(DiceRules.MinRoll, DiceRules.MaxRoll + 1);

        var win = DiceRules.IsWin(roll, request.Target, request.Direction);
        var multiplier = win ? DiceRules.GetMultiplier(request.Target, request.Direction, game.HouseEdge) : 0m;
        var sign = request.Direction == DiceDirection.Under ? "<" : ">";
        var outcome = $"Padlo {roll} (podmínka {sign} {request.Target})";

        var log = await SettleAsync(user, game, request.BetAmount, multiplier, outcome, false, cancellationToken);

        return new DiceResultDto(
            new GameResultDto(GameType.Dice, log.BetAmount, multiplier, log.Payout, outcome, user.Balance),
            roll, request.Target, request.Direction, DiceRules.GetWinChance(request.Target, request.Direction));
    }
}
