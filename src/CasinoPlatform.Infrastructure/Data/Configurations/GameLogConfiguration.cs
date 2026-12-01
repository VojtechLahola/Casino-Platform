using CasinoPlatform.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CasinoPlatform.Infrastructure.Data.Configurations;

public class GameLogConfiguration : IEntityTypeConfiguration<GameLog>
{
    public void Configure(EntityTypeBuilder<GameLog> builder)
    {
        builder.ToTable("GameLogs");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.BetAmount).HasPrecision(18, 2);
        builder.Property(g => g.Payout).HasPrecision(18, 2);
        builder.Property(g => g.Multiplier).HasPrecision(18, 4);
        builder.Property(g => g.Outcome).HasMaxLength(200);
        builder.Property(g => g.PlayedAt).IsRequired();

        builder.Ignore(g => g.IsWin);
        builder.Ignore(g => g.Profit);

        builder.HasOne(g => g.User)
               .WithMany(u => u.GameLogs)
               .HasForeignKey(g => g.UserId)
               .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(g => g.Game)
               .WithMany(g => g.GameLogs)
               .HasForeignKey(g => g.GameId)
               .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(g => new { g.UserId, g.PlayedAt });
    }
}
