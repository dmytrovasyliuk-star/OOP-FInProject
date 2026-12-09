using Application.Common.Interfaces.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Services;
using Infrastructure.Persistence;
using Infrastructure.Persistence.Repositories;
using Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Infrastructure;

public static class ConfigureInfrastructure
{
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(
                    connectionString,
                    npgsql => npgsql.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
                .UseSnakeCaseNamingConvention());

        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IWeaponRepository, WeaponRepository>();
        services.AddScoped<IWeaponCategoryRepository, WeaponCategoryRepository>();
        services.AddScoped<IWeaponImageRepository, WeaponImageRepository>();

        services.AddScoped<ICategoryQueries, CategoryRepository>();
        services.AddScoped<IWeaponQueries, WeaponRepository>();

        services.AddScoped<INotificationService, LoggingNotificationService>();
        services.AddScoped<IFileStorageService, LocalFileStorageService>();

        return services;
    }
}
