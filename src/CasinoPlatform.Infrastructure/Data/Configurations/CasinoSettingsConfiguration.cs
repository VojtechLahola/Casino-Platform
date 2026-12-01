using CasinoPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CasinoPlatform.Infrastructure.Data.Configurations;

public class CasinoSettingsConfiguration : IEntityTypeConfiguration<CasinoSettings>
{
    public void Configure(EntityTypeBuilder<CasinoSettings> builder)
    {
        builder.ToTable("CasinoSettings");
        builder.HasKey(s => s.Id);

        builder.Property(s => s.CasinoName).IsRequired().HasMaxLength(100);
        builder.Property(s => s.WelcomeBonus).HasPrecision(18, 2);

        builder.HasData(new CasinoSettings
        {
            Id = 1,
            CasinoName = "Casino Platform",
            WelcomeBonus = 1000m,
            RegistrationEnabled = true,
            MaintenanceMode = false
        });
    }
}
