using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class GameCatalogService : IGameCatalogService
{
    private readonly IGameRepository _games;
    private readonly IUnitOfWork _unitOfWork;

    public GameCatalogService(IGameRepository games, IUnitOfWork unitOfWork)
    {
        _games = games;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<GameDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var games = await _games.GetAllAsync(cancellationToken);
        return games.Select(g => g.ToDto()).ToList();
    }

    public async Task<GameDto> GetByTypeAsync(GameType type, CancellationToken cancellationToken = default)
    {
        var game = await _games.GetByTypeAsync(type, cancellationToken)
                   ?? throw new NotFoundException("Hra", type);
        return game.ToDto();
    }

    public async Task<GameEditDto> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var game = await _games.GetByIdAsync(id, cancellationToken)
                   ?? throw new NotFoundException("Hra", id);
        return game.ToEditDto();
    }

    public async Task UpdateAsync(GameEditDto dto, CancellationToken cancellationToken = default)
    {
        if (dto.MaxBet < dto.MinBet)
            throw new DomainException("Maximální sázka nesmí být menší než minimální.");

        var game = await _games.GetByIdAsync(dto.Id, cancellationToken)
                   ?? throw new NotFoundException("Hra", dto.Id);

        game.Name = dto.Name.Trim();
        game.Description = dto.Description?.Trim() ?? string.Empty;
        game.MinBet = dto.MinBet;
        game.MaxBet = dto.MaxBet;
        game.HouseEdge = dto.HouseEdge;
        game.IsActive = dto.IsActive;

        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
