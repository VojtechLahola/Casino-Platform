using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CasinoPlatform.Infrastructure.Data.Configurations;

public class GameConfiguration : IEntityTypeConfiguration<Game>
{
    public void Configure(EntityTypeBuilder<Game> builder)
    {
        builder.ToTable("Games");
        builder.HasKey(g => g.Id);

        builder.Property(g => g.Type).HasConversion<string>().HasMaxLength(30);
        builder.HasIndex(g => g.Type).IsUnique();

        builder.Property(g => g.Name).IsRequired().HasMaxLength(50);
        builder.Property(g => g.Description).HasMaxLength(500);
        builder.Property(g => g.MinBet).HasPrecision(18, 2);
        builder.Property(g => g.MaxBet).HasPrecision(18, 2);
        builder.Property(g => g.HouseEdge).HasPrecision(5, 4);

        builder.HasData(
            new Game
            {
                Id = 1, Type = GameType.CoinFlip, Name = "Coin Flip",
                Description = "Hod mincí – vsaď na Pannu nebo Orla. Výhra 1.95× sázky.",
                MinBet = 1m, MaxBet = 1000m, HouseEdge = 0.025m, IsActive = true
            },
            new Game
            {
                Id = 2, Type = GameType.WheelOfFortune, Name = "Kolo štěstí",
                Description = "Roztoč kolo a nech osud rozhodnout o násobiteli (0× až 3×).",
                MinBet = 1m, MaxBet = 500m, HouseEdge = 0m, IsActive = true
            },
            new Game
            {
                Id = 3, Type = GameType.Dice, Name = "Kostky",
                Description = "Zvol cíl 2–98 a směr (pod/nad). Čím menší šance, tím vyšší násobitel.",
                MinBet = 1m, MaxBet = 1000m, HouseEdge = 0.01m, IsActive = true
            },
            new Game
            {
                Id = 4, Type = GameType.Mines, Name = "Miny",
                Description = "Odkrývej políčka 5×5 a vyhni se minám. Vyber výhru kdykoli.",
                MinBet = 1m, MaxBet = 500m, HouseEdge = 0.01m, IsActive = true
            });
    }
}
