using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Domain.Entities;
using CasinoPlatform.Domain.Interfaces;
using CasinoPlatform.Infrastructure.Data;
using CasinoPlatform.Infrastructure.Identity;
using CasinoPlatform.Infrastructure.Repositories;
using CasinoPlatform.Infrastructure.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CasinoPlatform.Infrastructure;

public static class DependencyInjection
{
    /// <summary>Registrace databáze, Identity, repozitářů a infrastrukturních služeb.</summary>
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' nebyl nalezen v appsettings.json.");
        var serverVersion = ServerVersion.Parse(configuration["MySql:ServerVersion"] ?? "8.0.36-mysql");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(connectionString, serverVersion, mySql =>
            {
                mySql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName);
                mySql.EnableRetryOnFailure(maxRetryCount: 3);
            }));

        services
            .AddIdentity<User, IdentityRole<Guid>>(options =>
            {
                options.Password.RequiredLength = 6;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = false;
                options.User.RequireUniqueEmail = true;
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
            })
            .AddEntityFrameworkStores<ApplicationDbContext>()
            .AddErrorDescriber<CzechIdentityErrorDescriber>()
            .AddDefaultTokenProviders();

        // Repository pattern + Unit of Work
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IGameRepository, GameRepository>();
        services.AddScoped<IGameLogRepository, GameLogRepository>();
        services.AddScoped<IActiveGameRepository, ActiveGameRepository>();
        services.AddScoped<IWalletTransactionRepository, WalletTransactionRepository>();
        services.AddScoped<IPromoCodeRepository, PromoCodeRepository>();
        services.AddScoped<ISettingsRepository, SettingsRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        services.AddScoped<IIdentityService, IdentityService>();
        services.AddSingleton<IRandomProvider, CryptoRandomProvider>();

        return services;
    }
}
