using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services.Games;

/// <summary>
/// Společné kroky všech her dle diagramů: "Validace &amp; Srážka" (ověř a odečti sázku)
/// a vyhodnocení (připsání výhry + zápis do historie).
/// </summary>
public abstract class GamePlayServiceBase
{
    protected readonly IUserRepository Users;
    protected readonly IGameRepository Games;
    protected readonly IGameLogRepository GameLogs;
    protected readonly IWalletTransactionRepository Transactions;
    protected readonly ISettingsRepository Settings;
    protected readonly IRandomProvider Random;
    protected readonly IUnitOfWork UnitOfWork;

    protected GamePlayServiceBase(GameServiceDependencies deps)
    {
        Users = deps.Users;
        Games = deps.Games;
        GameLogs = deps.GameLogs;
        Transactions = deps.Transactions;
        Settings = deps.Settings;
        Random = deps.Random;
        UnitOfWork = deps.UnitOfWork;
    }

    /// <summary>Načte hru a hráče, ověří limity a zůstatek a odečte sázku.</summary>
    protected async Task<(User User, Game Game)> ValidateAndDebitAsync(
        Guid userId, GameType type, decimal betAmount, CancellationToken cancellationToken)
    {
        var settings = await Settings.GetAsync(cancellationToken);
        if (settings.MaintenanceMode)
            throw new DomainException("Kasino je v režimu údržby. Hry jsou dočasně nedostupné.");

        var game = await Games.GetByTypeAsync(type, cancellationToken)
                   ?? throw new NotFoundException("Hra", type);
        if (!game.IsActive)
            throw new DomainException($"Hra {game.Name} je momentálně nedostupná.");

        if (betAmount < game.MinBet || betAmount > game.MaxBet)
            throw new DomainException($"Sázka musí být v rozsahu {game.MinBet:N2} – {game.MaxBet:N2}.");
        if (decimal.Round(betAmount, 2) != betAmount)
            throw new DomainException("Sázka smí mít nejvýše 2 desetinná místa.");

        var user = await Users.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException("Uživatel", userId);

        user.Debit(betAmount); // InsufficientFundsException při nedostatku
        return (user, game);
    }

    /// <summary>Vyplatí výhru (sázka × násobitel), zapíše historii a pohyby na účtu a vše uloží.</summary>
    protected async Task<GameLog> SettleAsync(
        User user, Game game, decimal betAmount, decimal multiplier, string outcome,
        bool betAlreadyRecorded, CancellationToken cancellationToken)
    {
        var log = new GameLog
        {
            Id = Guid.NewGuid(),
            UserId = user.Id,
            GameId = game.Id,
            BetAmount = betAmount,
            Multiplier = multiplier,
            Payout = Math.Round(betAmount * multiplier, 2, MidpointRounding.ToZero),
            Outcome = outcome,
            PlayedAt = DateTime.UtcNow
        };
        await GameLogs.AddAsync(log, cancellationToken);

        if (!betAlreadyRecorded)
        {
            // zůstatek po sázce = aktuální zůstatek (výhra ještě nebyla připsána)
            await Transactions.AddAsync(
                WalletService.CreateTransaction(user, TransactionType.Bet, -betAmount, $"Sázka – {game.Name}", log.Id),
                cancellationToken);
        }

        if (log.Payout > 0)
        {
            user.Credit(log.Payout);
            await Transactions.AddAsync(
                WalletService.CreateTransaction(user, TransactionType.Win, log.Payout,
                    $"Výhra – {game.Name} ({multiplier:0.####}×)", log.Id),
                cancellationToken);
        }

        await UnitOfWork.SaveChangesAsync(cancellationToken);
        return log;
    }
}

/// <summary>Balíček závislostí sdílených všemi herními službami.</summary>
public record GameServiceDependencies(
    IUserRepository Users,
    IGameRepository Games,
    IGameLogRepository GameLogs,
    IWalletTransactionRepository Transactions,
    ISettingsRepository Settings,
    IRandomProvider Random,
    IUnitOfWork UnitOfWork);
