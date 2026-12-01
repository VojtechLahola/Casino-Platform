using CasinoPlatform.Application.Interfaces;
using CasinoPlatform.Application.Services;
using CasinoPlatform.Application.Services.Games;
using Microsoft.Extensions.DependencyInjection;

namespace CasinoPlatform.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAccountService, AccountService>();
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<IGameCatalogService, GameCatalogService>();
        services.AddScoped<IGameHistoryService, GameHistoryService>();
        services.AddScoped<IPromoCodeService, PromoCodeService>();
        services.AddScoped<IUserManagementService, UserManagementService>();
        services.AddScoped<ISettingsService, SettingsService>();
        services.AddScoped<IStatisticsService, StatisticsService>();

        services.AddScoped<GameServiceDependencies>();
        services.AddScoped<ICoinFlipService, CoinFlipService>();
        services.AddScoped<IWheelService, WheelService>();
        services.AddScoped<IDiceService, DiceService>();
        services.AddScoped<IMinesService, MinesService>();

        return services;
    }
}
