using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace CasinoPlatform.Infrastructure.Repositories;

public class SettingsRepository : ISettingsRepository
{
    private readonly ApplicationDbContext _context;

    public SettingsRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<CasinoSettings> GetAsync(CancellationToken cancellationToken = default)
    {
        var settings = await _context.CasinoSettings.OrderBy(s => s.Id).FirstOrDefaultAsync(cancellationToken);
        if (settings is not null)
            return settings;

        settings = new CasinoSettings();
        _context.CasinoSettings.Add(settings);
        return settings;
    }
}
