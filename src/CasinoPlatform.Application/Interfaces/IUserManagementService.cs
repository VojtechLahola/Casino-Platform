using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

/// <summary>Správa uživatelů administrátorem (bez možnosti měnit heslo / hash hesla).</summary>
public interface IUserManagementService
{
    Task<IReadOnlyList<UserDto>> GetUsersAsync(string? search, CancellationToken cancellationToken = default);

    Task<UserDto> GetUserAsync(Guid id, CancellationToken cancellationToken = default);

    Task<UserEditDto> GetForEditAsync(Guid id, CancellationToken cancellationToken = default);

    Task<OperationResult> UpdateAsync(UserEditDto dto, Guid editedById, CancellationToken cancellationToken = default);

    Task<OperationResult> DeleteAsync(Guid id, Guid currentUserId, CancellationToken cancellationToken = default);
}
