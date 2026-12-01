using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Domain.Enums;

namespace CasinoPlatform.Application.Interfaces;

public interface IGameCatalogService
{
    Task<IReadOnlyList<GameDto>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<GameDto> GetByTypeAsync(GameType type, CancellationToken cancellationToken = default);

    Task<GameEditDto> GetForEditAsync(int id, CancellationToken cancellationToken = default);

    Task UpdateAsync(GameEditDto dto, CancellationToken cancellationToken = default);
}
