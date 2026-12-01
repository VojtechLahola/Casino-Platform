using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace CasinoPlatform.Infrastructure.Identity;

public class IdentityService : IIdentityService
{
    private readonly UserManager<User> _userManager;
    private readonly SignInManager<User> _signInManager;

    public IdentityService(UserManager<User> userManager, SignInManager<User> signInManager)
    {
        _userManager = userManager;
        _signInManager = signInManager;
    }

    public async Task<(OperationResult Result, Guid UserId)> CreateUserAsync(string userName, string email, string password, string role)
    {
        var user = new User
        {
            UserName = userName,
            Email = email,
            CreatedAt = DateTime.UtcNow
        };

        var result = await _userManager.CreateAsync(user, password);
        if (!result.Succeeded)
            return (ToResult(result), Guid.Empty);

        var roleResult = await _userManager.AddToRoleAsync(user, role);
        return (ToResult(roleResult), user.Id);
    }

    public async Task<LoginResultDto> PasswordSignInAsync(string userName, string password, bool rememberMe)
    {
        var result = await _signInManager.PasswordSignInAsync(userName, password, rememberMe, lockoutOnFailure: true);
        if (result.Succeeded)
            return new LoginResultDto(true, false);
        if (result.IsLockedOut)
            return new LoginResultDto(false, true, "Účet je zablokovaný.");
        return new LoginResultDto(false, false, "Neplatné uživatelské jméno nebo heslo.");
    }

    public Task SignOutAsync() => _signInManager.SignOutAsync();

    public async Task<IReadOnlyList<string>> GetRolesAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return Array.Empty<string>();
        return (await _userManager.GetRolesAsync(user)).ToList();
    }

    public async Task<OperationResult> SetSingleRoleAsync(Guid userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return OperationResult.Failure("Uživatel nenalezen.");

        var current = await _userManager.GetRolesAsync(user);
        if (current.Count == 1 && current[0] == role)
            return OperationResult.Success();

        var removed = await _userManager.RemoveFromRolesAsync(user, current);
        if (!removed.Succeeded)
            return ToResult(removed);

        return ToResult(await _userManager.AddToRoleAsync(user, role));
    }

    public async Task<OperationResult> UpdateUserNameAndEmailAsync(Guid userId, string userName, string email)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return OperationResult.Failure("Uživatel nenalezen.");

        if (!string.Equals(user.UserName, userName, StringComparison.Ordinal))
        {
            var r = await _userManager.SetUserNameAsync(user, userName);
            if (!r.Succeeded)
                return ToResult(r);
        }

        if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase))
        {
            var r = await _userManager.SetEmailAsync(user, email);
            if (!r.Succeeded)
                return ToResult(r);
        }

        return OperationResult.Success();
    }

    public async Task<OperationResult> SetLockoutAsync(Guid userId, bool locked)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return OperationResult.Failure("Uživatel nenalezen.");

        await _userManager.SetLockoutEnabledAsync(user, true);
        var end = locked ? DateTimeOffset.MaxValue : (DateTimeOffset?)null;
        if (user.LockoutEnd == end || (!locked && user.LockoutEnd is null))
            return OperationResult.Success();

        return ToResult(await _userManager.SetLockoutEndDateAsync(user, end));
    }

    public async Task<bool> IsLockedOutAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        return user is not null && await _userManager.IsLockedOutAsync(user);
    }

    public async Task<OperationResult> DeleteUserAsync(Guid userId)
    {
        var user = await _userManager.FindByIdAsync(userId.ToString());
        if (user is null)
            return OperationResult.Failure("Uživatel nenalezen.");
        return ToResult(await _userManager.DeleteAsync(user));
    }

    private static OperationResult ToResult(IdentityResult result) =>
        result.Succeeded
            ? OperationResult.Success()
            : OperationResult.Failure(result.Errors.Select(e => e.Description));
}
