using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Web.Areas.Admin.Models;

public class UserDetailViewModel
{
    public UserDto User { get; init; } = null!;

    public IReadOnlyList<GameLogDto> RecentGames { get; init; } = Array.Empty<GameLogDto>();

    public IReadOnlyList<WalletTransactionDto> RecentTransactions { get; init; } = Array.Empty<WalletTransactionDto>();
}
