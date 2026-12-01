using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Games;

namespace CasinoPlatform.Application.Services.Games;

/// <summary>Diagram 1 – Coin Flip (Hod mincí).</summary>
public class CoinFlipService : GamePlayServiceBase, ICoinFlipService
{
    public CoinFlipService(GameServiceDependencies deps) : base(deps)
    {
    }

    public async Task<CoinFlipResultDto> PlayAsync(Guid userId, CoinFlipRequestDto request, CancellationToken cancellationToken = default)
    {
        // Validace & Srážka
        var (user, game) = await ValidateAndDebitAsync(userId, GameType.CoinFlip, request.BetAmount, cancellationToken);

        // RNG: 0 = Panna, 1 = Orel
        var landed = (CoinSide)Random.Next(0, 2);

        // Shoduje se s volbou?
        var win = landed == request.Choice;
        var multiplier = win ? CoinFlipRules.GetMultiplier(game.HouseEdge) : 0m;
        var outcome = $"Padl{(landed == CoinSide.Heads ? "a Panna" : " Orel")} (tip: {(request.Choice == CoinSide.Heads ? "Panna" : "Orel")})";

        var log = await SettleAsync(user, game, request.BetAmount, multiplier, outcome, false, cancellationToken);

        return new CoinFlipResultDto(
            new GameResultDto(GameType.CoinFlip, log.BetAmount, multiplier, log.Payout, outcome, user.Balance),
            request.Choice, landed);
    }
}
