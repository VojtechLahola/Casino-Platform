using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

/// <summary>
/// Abstrakce nad ASP.NET Identity (UserManager / SignInManager / RoleManager).
/// Implementace je v Infrastructure, aby Application a Presentation nezávisely na konkrétním frameworku.
/// </summary>
public interface IIdentityService
{
    Task<(OperationResult Result, Guid UserId)> CreateUserAsync(string userName, string email, string password, string role);

    Task<LoginResultDto> PasswordSignInAsync(string userName, string password, bool rememberMe);

    Task SignOutAsync();

    Task<IReadOnlyList<string>> GetRolesAsync(Guid userId);

    Task<OperationResult> SetSingleRoleAsync(Guid userId, string role);

    Task<OperationResult> UpdateUserNameAndEmailAsync(Guid userId, string userName, string email);

    Task<OperationResult> SetLockoutAsync(Guid userId, bool locked);

    Task<bool> IsLockedOutAsync(Guid userId);

    Task<OperationResult> DeleteUserAsync(Guid userId);
}
