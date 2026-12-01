using System.Text.Json;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Games;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services.Games;

/// <summary>Diagram 4 – Mines (Miny). Stavová hra uložená v ActiveGame.</summary>
public class MinesService : GamePlayServiceBase, IMinesService
{
    private readonly IActiveGameRepository _activeGames;

    public MinesService(GameServiceDependencies deps, IActiveGameRepository activeGames) : base(deps)
    {
        _activeGames = activeGames;
    }

    public async Task<MinesStateDto?> GetCurrentAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var active = await _activeGames.GetInProgressAsync(userId, GameType.Mines, cancellationToken);
        if (active is null)
            return null;

        var user = await Users.GetByIdAsync(userId, cancellationToken) ?? throw new NotFoundException("Uživatel", userId);
        return ToState(active, Deserialize(active), null, user.Balance);
    }

    public async Task<MinesStateDto> StartAsync(Guid userId, MinesStartRequestDto request, CancellationToken cancellationToken = default)
    {
        MinesRules.ValidateMineCount(request.MineCount);

        if (await _activeGames.GetInProgressAsync(userId, GameType.Mines, cancellationToken) is not null)
            throw new DomainException("Už máš rozehranou hru. Dokonči ji nebo vyber výhru.");

        // Validace & Srážka
        var (user, game) = await ValidateAndDebitAsync(userId, GameType.Mines, request.BetAmount, cancellationToken);

        // Generování mřížky: 25 políček (miny & bezpečí)
        var board = MinesBoard.Create(Random.PickDistinct(request.MineCount, MinesRules.GridSize));

        // Uložení stavu: mřížka & multiplikátor (1.0x)
        var active = new ActiveGame
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            GameId = game.Id,
            Game = game,
            BetAmount = request.BetAmount,
            MineCount = request.MineCount,
            CurrentMultiplier = 1m,
            GameState = Serialize(board),
            Status = ActiveGameStatus.InProgress,
            CreatedAt = DateTime.UtcNow
        };
        await _activeGames.AddAsync(active, cancellationToken);
        await Transactions.AddAsync(
            WalletService.CreateTransaction(user, TransactionType.Bet, -request.BetAmount, $"Sázka – {game.Name}"),
            cancellationToken);
        await UnitOfWork.SaveChangesAsync(cancellationToken);

        return ToState(active, board, null, user.Balance);
    }

    public async Task<MinesStateDto> RevealAsync(Guid userId, int position, CancellationToken cancellationToken = default)
    {
        var active = await GetInProgressOrThrowAsync(userId, cancellationToken);
        var board = Deserialize(active);
        var user = await Users.GetByIdAsync(userId, cancellationToken) ?? throw new NotFoundException("Uživatel", userId);

        // Je na políčku mina?
        if (!board.Reveal(position))
        {
            // PROHRA – konec hry, odhal miny
            Finish(active, board, ActiveGameStatus.Lost, 0m);
            await SettleAsync(user, active.Game, active.BetAmount, 0m,
                $"Mina na políčku {position + 1} ({active.MineCount} min, odkryto {board.RevealedPositions.Count})",
                betAlreadyRecorded: true, cancellationToken);
            return ToState(active, board, position, user.Balance);
        }

        // Zvýšení multiplikátoru, odkryj políčko
        active.CurrentMultiplier = MinesRules.GetMultiplier(active.MineCount, board.RevealedPositions.Count, active.Game.HouseEdge);
        active.GameState = Serialize(board);

        // Všechna bezpečná pole odkryta → automatický cash out
        if (board.SafeTilesLeft == 0)
            return await CashOutInternalAsync(user, active, board, cancellationToken);

        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return ToState(active, board, null, user.Balance);
    }

    public async Task<MinesStateDto> CashOutAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var active = await GetInProgressOrThrowAsync(userId, cancellationToken);
        var board = Deserialize(active);
        if (board.RevealedPositions.Count == 0)
            throw new DomainException("Před výběrem výhry musíš odkrýt alespoň jedno políčko.");

        var user = await Users.GetByIdAsync(userId, cancellationToken) ?? throw new NotFoundException("Uživatel", userId);
        return await CashOutInternalAsync(user, active, board, cancellationToken);
    }

    private async Task<MinesStateDto> CashOutInternalAsync(User user, ActiveGame active, MinesBoard board, CancellationToken cancellationToken)
    {
        // VÝHRA – vyplať (sázka × multiplikátor)
        Finish(active, board, ActiveGameStatus.CashedOut, active.CurrentMultiplier);
        await SettleAsync(user, active.Game, active.BetAmount, active.CurrentMultiplier,
            $"Cash out po {board.RevealedPositions.Count} polích ({active.MineCount} min)",
            betAlreadyRecorded: true, cancellationToken);
        return ToState(active, board, null, user.Balance);
    }

    private async Task<ActiveGame> GetInProgressOrThrowAsync(Guid userId, CancellationToken cancellationToken) =>
        await _activeGames.GetInProgressAsync(userId, GameType.Mines, cancellationToken)
        ?? throw new DomainException("Nemáš žádnou rozehranou hru Miny.");

    private static void Finish(ActiveGame active, MinesBoard board, ActiveGameStatus status, decimal multiplier)
    {
        active.Status = status;
        active.CurrentMultiplier = multiplier;
        active.FinishedAt = DateTime.UtcNow;
        active.GameState = Serialize(board);
    }

    private static MinesStateDto ToState(ActiveGame active, MinesBoard board, int? hitMine, decimal balance)
    {
        var finished = active.Status != ActiveGameStatus.InProgress;

        return new MinesStateDto(
            active.Id,
            active.BetAmount,
            active.MineCount,
            active.CurrentMultiplier,
            Math.Round(active.BetAmount * active.CurrentMultiplier, 2, MidpointRounding.ToZero),
            board.RevealedPositions.ToList(),
            finished ? board.MinePositions.ToList() : Array.Empty<int>(), // miny se klientovi neposílají během hry
            active.Status,
            hitMine,
            balance);
    }

    private static string Serialize(MinesBoard board) => JsonSerializer.Serialize(board);

    private static MinesBoard Deserialize(ActiveGame active) =>
        JsonSerializer.Deserialize<MinesBoard>(active.GameState) ?? throw new DomainException("Poškozený stav hry.");
}
