using CasinoPlatform.Application.DTOs;
using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Interfaces;

namespace CasinoPlatform.Application.Services;

public class SettingsService : ISettingsService
{
    private readonly ISettingsRepository _settings;
    private readonly IUnitOfWork _unitOfWork;

    public SettingsService(ISettingsRepository settings, IUnitOfWork unitOfWork)
    {
        _settings = settings;
        _unitOfWork = unitOfWork;
    }

    public async Task<SettingsDto> GetAsync(CancellationToken cancellationToken = default)
    {
        var s = await _settings.GetAsync(cancellationToken);
        return new SettingsDto
        {
            CasinoName = s.CasinoName,
            WelcomeBonus = s.WelcomeBonus,
            RegistrationEnabled = s.RegistrationEnabled,
            MaintenanceMode = s.MaintenanceMode
        };
    }

    public async Task UpdateAsync(SettingsDto dto, CancellationToken cancellationToken = default)
    {
        var s = await _settings.GetAsync(cancellationToken);
        s.CasinoName = dto.CasinoName.Trim();
        s.WelcomeBonus = dto.WelcomeBonus;
        s.RegistrationEnabled = dto.RegistrationEnabled;
        s.MaintenanceMode = dto.MaintenanceMode;
        await _unitOfWork.SaveChangesAsync(cancellationToken);
    }
}
