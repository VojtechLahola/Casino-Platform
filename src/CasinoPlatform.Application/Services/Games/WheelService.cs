using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Games;

namespace CasinoPlatform.Application.Services.Games;

/// <summary>Diagram 2 – Wheel of Fortune (Kolo štěstí).</summary>
public class WheelService : GamePlayServiceBase, IWheelService
{
    public WheelService(GameServiceDependencies deps) : base(deps)
    {
    }

    public async Task<WheelResultDto> SpinAsync(Guid userId, WheelRequestDto request, CancellationToken cancellationToken = default)
    {
        var (user, game) = await ValidateAndDebitAsync(userId, GameType.WheelOfFortune, request.BetAmount, cancellationToken);

        // RNG: náhodný index do pole násobitelů
        var index = Random.Next(0, WheelRules.SegmentCount);
        var multiplier = WheelRules.GetMultiplier(index);
        var outcome = $"Kolo se zastavilo na {multiplier:0.##}×";

        var log = await SettleAsync(user, game, request.BetAmount, multiplier, outcome, false, cancellationToken);

        return new WheelResultDto(
            new GameResultDto(GameType.WheelOfFortune, log.BetAmount, multiplier, log.Payout, outcome, user.Balance),
            index, WheelRules.Segments);
    }
}
