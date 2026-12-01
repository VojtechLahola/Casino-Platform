using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class PromoCodeService : IPromoCodeService
{
    private readonly IPromoCodeRepository _codes;
    private readonly IRepository<PromoCodeRedemption> _redemptions;
    private readonly IUserRepository _users;
    private readonly IWalletTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;

    public PromoCodeService(
        IPromoCodeRepository codes,
        IRepository<PromoCodeRedemption> redemptions,
        IUserRepository users,
        IWalletTransactionRepository transactions,
        IUnitOfWork unitOfWork)
    {
        _codes = codes;
        _redemptions = redemptions;
        _users = users;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<PromoCodeDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var codes = await _codes.GetAllAsync(cancellationToken);
        return codes.Select(c => c.ToDto()).ToList();
    }

    public async Task<PromoCodeEditDto> GetForEditAsync(int id, CancellationToken cancellationToken = default)
    {
        var code = await _codes.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Promo kód", id);
        return code.ToEditDto();
    }

    public async Task<int> CreateAsync(PromoCodeEditDto dto, CancellationToken cancellationToken = default)
    {
        var normalized = Normalize(dto.Code);
        if (await _codes.AnyAsync(c => c.Code == normalized, cancellationToken))
            throw new DomainException($"Kód {normalized} již existuje.");

        var code = new PromoCode
        {
            Code = normalized,
            Amount = dto.Amount,
            MaxUses = dto.MaxUses,
            ValidUntil = dto.ValidUntil,
            IsActive = dto.IsActive,
            CreatedAt = DateTime.UtcNow
        };
        await _codes.AddAsync(code, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return code.Id;
    }

    public async Task UpdateAsync(PromoCodeEditDto dto, CancellationToken cancellationToken = default)
    {
        var code = await _codes.GetByIdAsync(dto.Id, cancellationToken) ?? throw new NotFoundException("Promo kód", dto.Id);
        var normalized = Normalize(dto.Code);

        if (normalized != code.Code && await _codes.AnyAsync(c => c.Code == normalized, cancellationToken))
            throw new DomainException($"Kód {normalized} již existuje.");
        if (dto.MaxUses < code.UsedCount)
            throw new DomainException($"Kód už byl použit {code.UsedCount}×, max. počet použití nemůže být nižší.");

        code.Code = normalized;
        code.Amount = dto.Amount;
        code.MaxUses = dto.MaxUses;
        code.ValidUntil = dto.ValidUntil;
        code.IsActive = dto.IsActive;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var code = await _codes.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Promo kód", id);
        _codes.Delete(code);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<decimal> RedeemAsync(Guid userId, string code, CancellationToken cancellationToken = default)
    {
        var promo = await _codes.GetByCodeAsync(code, cancellationToken);
        if (promo is null || !promo.CanBeRedeemed(DateTime.UtcNow))
            throw new DomainException("Kód neexistuje, vypršel nebo už byl vyčerpán.");

        if (await _codes.IsRedeemedByUserAsync(promo.Id, userId, cancellationToken))
            throw new DomainException("Tento kód jsi už uplatnil.");

        var user = await _users.GetByIdAsync(userId, cancellationToken) ?? throw new NotFoundException("Uživatel", userId);

        user.Credit(promo.Amount);
        promo.UsedCount++;
        await _redemptions.AddAsync(new PromoCodeRedemption
        {
            PromoCodeId = promo.Id,
            UserId = user.Id,
            RedeemedAt = DateTime.UtcNow
        }, cancellationToken);
        await _transactions.AddAsync(
            WalletService.CreateTransaction(user, TransactionType.PromoCode, promo.Amount, $"Promo kód {promo.Code}"),
            cancellationToken);

        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return promo.Amount;
    }

    private static string Normalize(string code) => code.Trim().ToUpperInvariant();
}
