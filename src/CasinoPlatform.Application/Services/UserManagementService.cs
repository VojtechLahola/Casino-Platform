using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Constants;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Exceptions;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class UserManagementService : IUserManagementService
{
    private readonly IUserRepository _users;
    private readonly IIdentityService _identity;
    private readonly IWalletTransactionRepository _transactions;
    private readonly IUnitOfWork _unitOfWork;

    public UserManagementService(
        IUserRepository users,
        IIdentityService identity,
        IWalletTransactionRepository transactions,
        IUnitOfWork unitOfWork)
    {
        _users = users;
        _identity = identity;
        _transactions = transactions;
        _unitOfWork = unitOfWork;
    }

    public async Task<IReadOnlyList<UserDto>> GetUsersAsync(string? search, CancellationToken cancellationToken = default)
    {
        var users = await _users.SearchAsync(search, cancellationToken);
        var result = new List<UserDto>(users.Count);
        foreach (var u in users)
        {
            var roles = await _identity.GetRolesAsync(u.Id);
            var locked = u.LockoutEnd.HasValue && u.LockoutEnd > DateTimeOffset.UtcNow;
            result.Add(new UserDto(u.Id, u.UserName ?? "", u.Email ?? "", u.Balance, u.CreatedAt, locked, roles));
        }
        return result;
    }

    public async Task<UserDto> GetUserAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var u = await _users.GetByIdAsync(id, cancellationToken) ?? throw new NotFoundException("Uživatel", id);
        var roles = await _identity.GetRolesAsync(id);
        return new UserDto(u.Id, u.UserName ?? "", u.Email ?? "", u.Balance, u.CreatedAt,
            await _identity.IsLockedOutAsync(id), roles);
    }

    public async Task<UserEditDto> GetForEditAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var user = await GetUserAsync(id, cancellationToken);
        return new UserEditDto
        {
            Id = user.Id,
            UserName = user.UserName,
            Email = user.Email,
            Balance = user.Balance,
            Role = user.Roles.FirstOrDefault() ?? Roles.Customer,
            IsLockedOut = user.IsLockedOut
        };
    }

    public async Task<OperationResult> UpdateAsync(UserEditDto dto, Guid editedById, CancellationToken cancellationToken = default)
    {
        if (!Roles.All.Contains(dto.Role))
            return OperationResult.Failure("Neplatná role.");

        if (dto.Id == editedById && (dto.Role != Roles.Admin || dto.IsLockedOut))
            return OperationResult.Failure("Nemůžeš sám sobě odebrat roli administrátora ani zablokovat svůj účet.");

        // Jméno a e-mail přes Identity (kvůli normalizaci a unikátnosti). Heslo se zde NEMĚNÍ.
        var result = await _identity.UpdateUserNameAndEmailAsync(dto.Id, dto.UserName.Trim(), dto.Email.Trim());
        if (!result.Succeeded)
            return result;

        result = await _identity.SetSingleRoleAsync(dto.Id, dto.Role);
        if (!result.Succeeded)
            return result;

        result = await _identity.SetLockoutAsync(dto.Id, dto.IsLockedOut);
        if (!result.Succeeded)
            return result;

        // Úprava zůstatku se zapisuje jako transakce
        var user = await _users.GetByIdAsync(dto.Id, cancellationToken) ?? throw new NotFoundException("Uživatel", dto.Id);
        var diff = dto.Balance - user.Balance;
        if (diff != 0)
        {
            user.SetBalance(dto.Balance);
            await _transactions.AddAsync(
                WalletService.CreateTransaction(user, TransactionType.AdminAdjustment, diff, "Úprava zůstatku administrátorem"),
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> DeleteAsync(Guid id, Guid currentUserId, CancellationToken cancellationToken = default)
    {
        if (id == currentUserId)
            return OperationResult.Failure("Nemůžeš smazat svůj vlastní účet.");

        return await _identity.DeleteUserAsync(id);
    }
}
