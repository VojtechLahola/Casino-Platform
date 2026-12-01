using CasinoPlatform.Application.DTOs;

namespace CasinoPlatform.Application.Interfaces;

public interface ISettingsService
{
    Task<SettingsDto> GetAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(SettingsDto dto, CancellationToken cancellationToken = default);
}
