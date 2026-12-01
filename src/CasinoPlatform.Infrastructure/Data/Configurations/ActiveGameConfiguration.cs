using CasinoPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CasinoPlatform.Infrastructure.Data.Configurations;

public class ActiveGameConfiguration : IEntityTypeConfiguration<ActiveGame>
{
    public void Configure(EntityTypeBuilder<ActiveGame> builder)
    {
        builder.ToTable("ActiveGames");
        builder.HasKey(a => a.Id);

        builder.Property(a => a.GameState).IsRequired().HasColumnType("longtext");
        builder.Property(a => a.BetAmount).HasPrecision(18, 2);
        builder.Property(a => a.CurrentMultiplier).HasPrecision(18, 4);
        builder.Property(a => a.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(a => a.User)
               .WithMany(u => u.ActiveGames)
               .HasForeignKey(a => a.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(a => a.Game)
               .WithMany(g => g.ActiveGames)
               .HasForeignKey(a => a.GameId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(a => new { a.UserId, a.GameId, a.Status });
    }
}
