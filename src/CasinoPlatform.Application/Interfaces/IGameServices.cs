using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

public interface ICoinFlipService
{
    Task<CoinFlipResultDto> PlayAsync(Guid userId, CoinFlipRequestDto request, CancellationToken cancellationToken = default);
}

public interface IWheelService
{
    Task<WheelResultDto> SpinAsync(Guid userId, WheelRequestDto request, CancellationToken cancellationToken = default);
}

public interface IDiceService
{
    Task<DiceResultDto> RollAsync(Guid userId, DiceRequestDto request, CancellationToken cancellationToken = default);
}

public interface IMinesService
{
    Task<MinesStateDto?> GetCurrentAsync(Guid userId, CancellationToken cancellationToken = default);

    Task<MinesStateDto> StartAsync(Guid userId, MinesStartRequestDto request, CancellationToken cancellationToken = default);

    Task<MinesStateDto> RevealAsync(Guid userId, int position, CancellationToken cancellationToken = default);

    Task<MinesStateDto> CashOutAsync(Guid userId, CancellationToken cancellationToken = default);
}
