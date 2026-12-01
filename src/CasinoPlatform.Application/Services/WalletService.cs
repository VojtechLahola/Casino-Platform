using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class WalletService : IWalletService
{
    private readonly IUserRepository _users;
    private readonly IWalletTransactionRepository _transactions;

    public WalletService(IUserRepository users, IWalletTransactionRepository transactions)
    {
        _users = users;
        _transactions = transactions;
    }

    public async Task<BalanceDto> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken)
                   ?? throw new NotFoundException("Uživatel", userId);
        return new BalanceDto(user.Id, user.Balance);
    }

    public async Task<PagedResult<WalletTransactionDto>> GetTransactionsAsync(
        Guid? userId, int page, int pageSize = 20, CancellationToken cancellationToken = default)
    {
        page = Math.Max(1, page);
        var (items, total) = await _transactions.GetPagedAsync(userId, page, pageSize, cancellationToken);
        return new PagedResult<WalletTransactionDto>(items.Select(t => t.ToDto()).ToList(), total, page, pageSize);
    }

    /// <summary>Pomocná metoda pro ostatní služby: vytvoří záznam o pohybu na účtu (bez uložení).</summary>
    internal static WalletTransaction CreateTransaction(
        User user, TransactionType type, decimal amount, string description, Guid? gameLogId = null) => new()
    {
        Id = Guid.NewGuid(),
        UserId = user.Id,
        Type = type,
        Amount = amount,
        BalanceAfter = user.Balance,
        Description = description,
        GameLogId = gameLogId,
        CreatedAt = DateTime.UtcNow
    };
}
