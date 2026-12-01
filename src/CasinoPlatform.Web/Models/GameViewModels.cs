using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Web.Models;

public class LobbyViewModel
{
    public IReadOnlyList<GameDto> Games { get; init; } = Array.Empty<GameDto>();

    public IReadOnlyList<GameLogDto> RecentGames { get; init; } = Array.Empty<GameLogDto>();

    public decimal? Balance { get; init; }
}

public class CoinFlipViewModel
{
    public GameDto Game { get; init; } = null!;

    public CoinFlipRequestDto Request { get; init; } = new();

    public CoinFlipResultDto? Result { get; init; }

    public decimal WinMultiplier { get; init; }
}

public class WheelViewModel
{
    public GameDto Game { get; init; } = null!;

    public WheelRequestDto Request { get; init; } = new();

    public WheelResultDto? Result { get; init; }

    public IReadOnlyList<decimal> Segments { get; init; } = Array.Empty<decimal>();
}

public class DiceViewModel
{
    public GameDto Game { get; init; } = null!;

    public DiceRequestDto Request { get; init; } = new();

    public DiceResultDto? Result { get; init; }
}

public class MinesViewModel
{
    public GameDto Game { get; init; } = null!;

    public MinesStartRequestDto Request { get; init; } = new();

    public MinesStateDto? State { get; init; }
}

public class WalletViewModel
{
    public decimal Balance { get; init; }

    public Application.Common.PagedResult<WalletTransactionDto> Transactions { get; init; } = null!;

    public RedeemPromoCodeDto Redeem { get; init; } = new();
}
