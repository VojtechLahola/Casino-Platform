using CasinoPlatform.Domain.Constants;
using CasinoPlatform.Domain.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CasinoPlatform.Infrastructure.Data;

/// <summary>
/// Aplikuje migrace a založí role a výchozí účty (admin / manager / hráč).
/// Hry a nastavení se seedují přímo v migraci (HasData).
/// </summary>
public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var provider = scope.ServiceProvider;
        var logger = provider.GetRequiredService<ILoggerFactory>().CreateLogger(typeof(DbSeeder));

        var context = provider.GetRequiredService<ApplicationDbContext>();
        await context.Database.MigrateAsync();

        var roleManager = provider.GetRequiredService<RoleManager<IdentityRole<Guid>>>();
        foreach (var role in Roles.All)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole<Guid>(role));
        }

        var userManager = provider.GetRequiredService<UserManager<User>>();
        await EnsureUserAsync(userManager, logger, "admin", "admin@casino.local", "Admin123!", Roles.Admin, 0m);
        await EnsureUserAsync(userManager, logger, "manager", "manager@casino.local", "Manager123!", Roles.Manager, 0m);
        await EnsureUserAsync(userManager, logger, "hrac", "hrac@casino.local", "Hrac123!", Roles.Customer, 1000m);
    }

    private static async Task EnsureUserAsync(
        UserManager<User> userManager, ILogger logger,
        string userName, string email, string password, string role, decimal balance)
    {
        if (await userManager.FindByNameAsync(userName) is not null)
            return;

        var user = new User
        {
            UserName = userName,
            Email = email,
            EmailConfirmed = true,
            CreatedAt = DateTime.UtcNow,
            WelcomeBonusClaimed = true
        };
        user.SetBalance(balance);

        var result = await userManager.CreateAsync(user, password);
        if (!result.Succeeded)
        {
            logger.LogError("Nepodařilo se vytvořit uživatele {User}: {Errors}", userName,
                string.Join("; ", result.Errors.Select(e => e.Description)));
            return;
        }

        await userManager.AddToRoleAsync(user, role);
        logger.LogInformation("Vytvořen výchozí uživatel {User} ({Role}).", userName, role);
    }
}
