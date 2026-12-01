using CasinoPlatform.Application.Common;
using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

public interface IAccountService
{
    /// <summary>Registrace zákazníka + připsání uvítacího bonusu + přihlášení.</summary>
    Task<OperationResult> RegisterAsync(RegisterDto dto, CancellationToken cancellationToken = default);

    Task<LoginResultDto> LoginAsync(LoginDto dto);

    Task LogoutAsync();

    Task<bool> IsRegistrationEnabledAsync(CancellationToken cancellationToken = default);
}
