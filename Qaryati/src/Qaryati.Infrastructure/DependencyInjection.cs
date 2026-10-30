using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qaryati.Application.Auth;
using Qaryati.Infrastructure.Auth;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;
using Qaryati.Infrastructure.Sorting.Village.Classes;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Infrastructure.Repositories;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Population.Classes;
using Qaryati.Application.Population.Mappers;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Sources.Mappers;
using Qaryati.Infrastructure.Storage;
using Qaryati.Application.Repositories.Interfaces;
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
        services.AddScoped<IVillageSortStrategy, VillageNameSortStrategy>();
        services.AddScoped<IVillageSortStrategy, VillageGovernorateSortStrategy>();
        services.AddScoped<IVillageSortStrategy, VillageCreatedAtSortStrategy>();
        services.AddScoped<IVillageSortStrategy, VillageUpdatedAtSortStrategy>();
        services.AddScoped<VillageSortStrategyResolver>();
        services.AddScoped<IPopulationRecordRepository, PopulationRecordRepository>();
        services.AddScoped<PopulationRecordMapper>();
        services.AddScoped<IPopulationRecordService, PopulationRecordService>();
        services.AddScoped<IInformationSourceRepository, InformationSourceRepository>();
        services.AddScoped<IInformationSourceService, InformationSourceService>();
        services.AddScoped<InformationSourceMapper>();
        services.AddScoped<IVillageNameRepository, VillageNameRepository>();
        services.AddScoped<IVillageNameService, VillageNameService>();
        services.AddScoped<IVillageService, VillageService>();
        services.AddScoped<IVillageImageRepository, VillageImageRepository>();
        services.AddScoped<IVillageImageStorage, VillageImageStorage>();
        services.AddScoped<IVillageImageService, VillageImageService>();
        services.AddScoped<IVillageLocationRepository, VillageLocationRepository>();
        services.AddScoped<IVillageLocationService, VillageLocationService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IIdentityService, IdentityService>();
        return services;
    }
}
