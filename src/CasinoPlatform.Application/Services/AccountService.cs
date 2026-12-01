using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Constants;
using CasinoPlatform.Domain.Enums;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class AccountService : IAccountService
{
    private readonly IIdentityService _identity;
    private readonly IUserRepository _users;
    private readonly IWalletTransactionRepository _transactions;
    private readonly ISettingsRepository _settings;
    private readonly IUnitOfWork _unitOfWork;

    public AccountService(
        IIdentityService identity,
        IUserRepository users,
        IWalletTransactionRepository transactions,
        ISettingsRepository settings,
        IUnitOfWork unitOfWork)
    {
        _identity = identity;
        _users = users;
        _transactions = transactions;
        _settings = settings;
        _unitOfWork = unitOfWork;
    }

    public async Task<bool> IsRegistrationEnabledAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _settings.GetAsync(cancellationToken);
        return settings.RegistrationEnabled;
    }

    public async Task<OperationResult> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default)
    {
        var settings = await _settings.GetAsync(cancellationToken);
        if (!settings.RegistrationEnabled)
            return OperationResult.Failure("Registrace jsou momentálně vypnuté.");

        var (result, userId) = await _identity.CreateUserAsync(dto.UserName.Trim(), dto.Email.Trim(), dto.Password, Roles.Customer);
        if (!result.Succeeded)
            return result;

        // F2: Uvítací bonus
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is not null && !user.WelcomeBonusClaimed && settings.WelcomeBonus > 0)
        {
            user.Credit(settings.WelcomeBonus);
            user.WelcomeBonusClaimed = true;
            await _transactions.AddAsync(
                WalletService.CreateTransaction(user, TransactionType.WelcomeBonus, settings.WelcomeBonus, "Uvítací bonus"),
                cancellationToken);
            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }

        await _identity.PasswordSignInAsync(dto.UserName.Trim(), dto.Password, rememberMe: false);
        return OperationResult.Success();
    }

    public Task<LoginResultDto> LoginAsync(LoginDto dto) =>
        _identity.PasswordSignInAsync(dto.UserName.Trim(), dto.Password, dto.RememberMe);

    public Task LogoutAsync() => _identity.SignOutAsync();
}
