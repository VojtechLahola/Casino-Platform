using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

public interface IWalletService
{
    Task<BalanceDto> GetBalanceAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<PagedResult<WalletTransactionDto>> GetTransactionsAsync(Guid? userId, int page, int pageSize = 20, CancellationToken cancellationToken = default);
}
