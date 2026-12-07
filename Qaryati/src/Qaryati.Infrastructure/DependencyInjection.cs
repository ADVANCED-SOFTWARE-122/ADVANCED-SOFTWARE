using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Qaryati.Application.Auth;
using Qaryati.Application.Repositories.Interfaces;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Population.Classes;
using Qaryati.Application.Population.Mappers;
using Qaryati.Application.Sources.Interfaces;
using Qaryati.Application.Sources.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Infrastructure.Auth;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Persistence;
using Qaryati.Infrastructure.Sorting.Village.Interfaces;
using Qaryati.Infrastructure.Sorting.Village.Classes;
using Qaryati.Infrastructure.Repositories;
using Qaryati.Infrastructure.Repositories.Classes;
using Qaryati.Infrastructure.Storage;
using Qaryati.Infrastructure.GoogleMaps.Clients;
using Qaryati.Infrastructure.GoogleMaps.Configuration;
using Qaryati.Infrastructure.GoogleMaps.Services;
using Qaryati.Application.Heritage.Interfaces;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Application.Economy.Interfaces;
using Qaryati.Application.Geography;
using Qaryati.Application.Recommendations;
using Qaryati.Application.VillageGraph;
using Qaryati.Application.Routes;
using Qaryati.Infrastructure.Routes;
using Qaryati.Application.Clustering;
using Qaryati.Application.PopulationAnalytics;
using Qaryati.Application.Jobs;
using Qaryati.Infrastructure.Jobs;
namespace Qaryati.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("QaryatiDatabase");
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException("Connection string 'QaryatiDatabase' is not configured.");
        }
        services.AddDbContext<QaryatiDbContext>(options => options.UseNpgsql(connectionString));
        services.AddIdentityServices();
        services.AddScoped<IVillageRepository, VillageRepository>();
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
        services.Configure<GoogleMapsOptions>(configuration.GetSection(GoogleMapsOptions.SectionName));
        services.AddHttpClient<IGoogleRoutesClient, GoogleRoutesClient>(client => client.Timeout = TimeSpan.FromSeconds(15));
        services.AddScoped<IVillageRouteService, GoogleRoutesService>();
        services.AddScoped<IVillageLocationRouteService, VillageLocationRouteService>();
        services.AddScoped<IJwtTokenService, JwtTokenService>();
        services.AddScoped<IIdentityService, IdentityService>();
        services.AddScoped<IHistoricalEventRepository, HistoricalEventRepository>();
        services.AddScoped<IHeritageSiteRepository, HeritageSiteRepository>();
        services.AddScoped<IPublicFacilityRepository, PublicFacilityRepository>();
        services.AddScoped<IEconomicActivityRepository, EconomicActivityRepository>();
        services.AddScoped<IVillageRelationshipRepository, VillageRelationshipRepository>();
        services.AddScoped<IGeoSearchRepository, GeoSearchRepository>();
        services.AddScoped<IGeoSearchService, GeoSearchService>();
        services.AddScoped<IVillageRecommendationService, VillageRecommendationService>();
        services.AddScoped<IVillageRecommendationRepository, VillageRecommendationRepository>();
        services.AddScoped<IVillageGraphRepository, VillageGraphRepository>();
        services.AddScoped<IRouteVillageRepository, RouteVillageRepository>();
        services.AddScoped<IRouteCostProvider, StraightLineRouteCostProvider>();
        services.AddScoped<IRouteCostProvider, DrivingRouteCostProvider>();
        services.AddScoped<IGovernorateAnalyticsRepository, GovernorateAnalyticsRepository>();
        services.AddScoped<IClusterVillageRepository, ClusterVillageRepository>();
        services.AddScoped<IGeoAnomalyRepository, GeoAnomalyRepository>();
        services.AddScoped<IPopulationAnalyticsRepository, PopulationAnalyticsRepository>();
        services.AddScoped<Application.PopulationAnalytics.IPopulationAnalyticsService, PopulationAnalyticsService>();
        services.AddScoped<IPopulationForecastRepository, PopulationForecastRepository>();
        services.AddScoped<IPopulationDensityRepository, PopulationDensityRepository>();
        services.AddScoped<IHistoryTimelineRepository, HistoryTimelineRepository>();
        services.AddScoped<IHeritagePriorityRepository, HeritagePriorityRepository>();
        services.AddScoped<IBackgroundJobRepository, BackgroundJobRepository>();
        services.AddScoped<IBackgroundJobExecutor, BackgroundJobExecutor>();
        services.AddHostedService<BackgroundJobWorker>();
        return services;
    }
}
