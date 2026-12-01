using CasinoPlatform.Domain.Entities;

namespace CasinoPlatform.Domain.Interfaces;

public interface IWalletTransactionRepository : IRepository<WalletTransaction>
{
    Task<(IReadOnlyList<WalletTransaction> Items, int TotalCount)> GetPagedAsync(
        Guid? userId, int page, int pageSize, CancellationToken cancellationToken = default);
}
