using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Domain.Entities;

namespace CasinoPlatform.Application.Services;

/// <summary>Ruční mapování entit na DTO.</summary>
internal static class Mappings
{
    public static GameDto ToDto(this Game g) =>
        new(g.Id, g.Type, g.Name, g.Description, g.MinBet, g.MaxBet, g.HouseEdge, g.IsActive);

    public static GameEditDto ToEditDto(this Game g) => new()
    {
        Id = g.Id,
        Type = g.Type,
        Name = g.Name,
        Description = g.Description,
        MinBet = g.MinBet,
        MaxBet = g.MaxBet,
        HouseEdge = g.HouseEdge,
        IsActive = g.IsActive
    };

    public static GameLogDto ToDto(this GameLog l) =>
        new(l.Id, l.UserId, l.User?.UserName ?? string.Empty, l.Game.Type, l.Game.Name,
            l.BetAmount, l.Multiplier, l.Payout, l.Outcome, l.PlayedAt);

    public static WalletTransactionDto ToDto(this WalletTransaction t) =>
        new(t.Id, t.UserId, t.User?.UserName ?? string.Empty, t.Type, t.Amount, t.BalanceAfter, t.Description, t.CreatedAt);

    public static PromoCodeDto ToDto(this PromoCode p) =>
        new(p.Id, p.Code, p.Amount, p.MaxUses, p.UsedCount, p.ValidUntil, p.IsActive, p.CreatedAt);

    public static PromoCodeEditDto ToEditDto(this PromoCode p) => new()
    {
        Id = p.Id,
        Code = p.Code,
        Amount = p.Amount,
        MaxUses = p.MaxUses,
        ValidUntil = p.ValidUntil,
        IsActive = p.IsActive
    };

    public static ActiveGameDto ToDto(this ActiveGame a) =>
        new(a.Id, a.User?.UserName ?? string.Empty, a.Game?.Name ?? string.Empty, a.BetAmount, a.MineCount,
            a.CurrentMultiplier, a.Status, a.CreatedAt);
}
