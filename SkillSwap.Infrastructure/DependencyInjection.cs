using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SkillSwap.Application.Interfaces;
using SkillSwap.Application.Services;
using SkillSwap.Infrastructure.Data;
using SkillSwap.Infrastructure.Services;

namespace SkillSwap.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddSkillSwapInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<SkillSwapDbContext>(options => options.UseSqlServer(configuration.GetConnectionString("SkillSwapConnection")));
        services.AddScoped<ISkillSwapRepository, EfSkillSwapRepository>();
        services.AddScoped<IBookingService, BookingService>();
        services.AddScoped<ICategoryService, CategoryService>();
        services.AddScoped<ISkillService, SkillService>();
        services.AddScoped<IWalletService, WalletService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IProfileService, ProfileService>();
        return services;
    }
}
