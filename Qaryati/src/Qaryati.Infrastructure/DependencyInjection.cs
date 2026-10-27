using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qaryati.Application.Auth;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Infrastructure.Auth;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Repositories.Classes;
namespace Qaryati.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString =
            configuration.GetConnectionString("QaryatiDatabase");

        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                "Connection string 'QaryatiDatabase' is not configured.");
        }

        services.AddScoped<IVillageRepository, VillageRepository>();
        services.AddDbContext<QaryatiDbContext>(options => options.UseNpgsql(connectionString));
        services.AddIdentityServices();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }
}




