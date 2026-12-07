using FluentValidation;
using Microsoft.OpenApi;
using Qaryati.Application.Heritage.Classes;
using Qaryati.Application.Heritage.Interfaces;
using Qaryati.Application.Heritage.Mappers;
using Qaryati.Application.History.Classes;
using Qaryati.Application.History.Interfaces;
using Qaryati.Application.History.Mappers;
using Qaryati.Application.Population.Classes;
using Qaryati.Application.Population.Interfaces;
using Qaryati.Application.Services.Classes;
using Qaryati.Application.Services.Interfaces;
using Qaryati.Application.Validation;
using Qaryati.Auth;
using Qaryati.Exceptions;
using Qaryati.Infrastructure;
using Qaryati.Infrastructure.Identity;
using Qaryati.Infrastructure.Sorting.Village.Classes;
using Qaryati.Application.Imports;
using Qaryati.Contracts.DTO.Requests.Imports;
using Qaryati.Infrastructure.Imports;
using Qaryati.Application.Facilities.Classes;
using Qaryati.Application.Facilities.Interfaces;
using Qaryati.Application.Facilities.Mappers;
using Qaryati.Application.Economy.Interfaces;
using Qaryati.Application.Economy.Classes;
using Qaryati.Application.Mappers;
using Qaryati.Application.Villages.Interfaces;
using Qaryati.Application.Villages.Classes;
using Qaryati.Application.Villages.Mappers;
using Qaryati.Application.Geography;
using Qaryati.Application.Recommendations;
using Qaryati.Application.VillageGraph;
using Qaryati.Application.VillageGraph.Strategies;
using Qaryati.Application.Routes;
using Qaryati.Application.Routes.Strategies;
using Qaryati.Application.Clustering;
using Qaryati.Application.Clustering.Strategies;
using Qaryati.Application.GeoAnomalies;
using Qaryati.Application.GeoAnomalies.Strategies;
using Qaryati.Application.PopulationAnalytics;
using Qaryati.Application.PopulationAnalytics.Strategies;
using Qaryati.Application.PopulationForecasting;
using Qaryati.Application.PopulationForecasting.Strategies;
using Qaryati.Application.PopulationDensity;
using Qaryati.Application.PopulationDensity.Strategies;
using Qaryati.Application.HistoryTimeline;
using Qaryati.Application.HistoryTimeline.Strategies;
using Qaryati.Application.HeritagePreservation;
using Qaryati.Application.Jobs;
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Paste the JWT token only (without the word Bearer)."
    });

    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement
    {
        [new OpenApiSecuritySchemeReference("Bearer", document)] = []
    });
});
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddValidatorsFromAssemblyContaining<CalculateVillageRouteValidator>();
builder.Services.AddScoped<IVillageService, VillageService>();
builder.Services.AddScoped<IVillageNameService, VillageNameService>();
builder.Services.AddScoped<VillageSortStrategyResolver, VillageSortStrategyResolver>();
builder.Services.AddScoped<IPopulationRecordService, PopulationRecordService>();
builder.Services.AddScoped<IInformationSourceService, InformationSourceService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IHistoricalEventService, HistoricalEventService>();
builder.Services.AddScoped<HistoricalEventMapper>();
builder.Services.AddScoped<IHeritageSiteService, HeritageSiteService>();
builder.Services.AddScoped<HeritageSiteMapper>();
builder.Services.AddScoped<IPublicFacilityService, PublicFacilityService>();
builder.Services.AddScoped<PublicFacilityMapper>();
builder.Services.AddScoped<IEconomicActivityService, EconomicActivityService>();
builder.Services.AddScoped<EconomicActivityMapper>();
builder.Services.AddJwtAuthentication(builder.Configuration);
builder.Services.AddScoped<IVillageRelationshipService, VillageRelationshipService>();
builder.Services.AddScoped<VillageRelationshipMapper>();
builder.Services.AddScoped<IVillageRelationshipService, VillageRelationshipService>();
builder.Services.AddScoped<VillageRelationshipMapper>();
builder.Services.AddScoped<IImportParser, CsvImportParser>();
builder.Services.AddScoped<IImportParser, JsonImportParser>();
builder.Services.AddScoped<IImportLookupRepository, ImportLookupRepository>();
builder.Services.AddScoped<IImportBatchRepository, ImportBatchRepository>();
builder.Services.AddScoped<IValidator<VillageImportRequest>, VillageImportValidator>();
builder.Services.AddScoped<IValidator<PopulationImportRequest>, PopulationImportValidator>();
builder.Services.AddScoped<ImportValidationPipeline<VillageImportRequest>>();
builder.Services.AddScoped<ImportValidationPipeline<PopulationImportRequest>>();
builder.Services.AddScoped<ImportService>();
builder.Services.AddScoped<IImportService>(sp => sp.GetRequiredService<ImportService>());
builder.Services.AddScoped<IBackgroundImportService>(sp => sp.GetRequiredService<ImportService>());
builder.Services.AddScoped<IGeoSearchService, GeoSearchService>();
builder.Services.AddScoped<IVillageRecommendationService, VillageRecommendationService>();
builder.Services.AddScoped<IVillageGraphService, VillageGraphService>();
builder.Services.AddScoped<IGraphTraversalStrategy, BfsTraversalStrategy>();
builder.Services.AddScoped<IGraphTraversalStrategy, DfsTraversalStrategy>();
builder.Services.AddScoped<IGraphComponentStrategy, WeakComponentsStrategy>();
builder.Services.AddScoped<IGraphComponentStrategy, StrongComponentsStrategy>();
builder.Services.AddScoped<IGraphPathStrategy, BfsShortestPathStrategy>();
builder.Services.AddScoped<IGraphCycleStrategy, DirectedCycleStrategy>();
builder.Services.AddScoped<IRouteOptimizationService, RouteOptimizationService>();
builder.Services.AddScoped<IRouteOrderingStrategy, NearestNeighborRouteStrategy>();
builder.Services.AddScoped<IRouteOrderingStrategy, TwoOptRouteStrategy>();
builder.Services.AddScoped<IGovernorateAnalyticsService, GovernorateAnalyticsService>();
builder.Services.AddScoped<IGeographicClusteringService, GeographicClusteringService>();
builder.Services.AddScoped<IGeographicClusteringStrategy, DbscanClusteringStrategy>();
builder.Services.AddScoped<IGeographicClusteringStrategy, KMeansClusteringStrategy>();
builder.Services.AddScoped<IGeoAnomalyService, GeoAnomalyService>();
builder.Services.AddScoped<IGeoAnomalyStrategy, InvalidCoordinatesStrategy>();
builder.Services.AddScoped<IGeoAnomalyStrategy, DuplicateCoordinatesStrategy>();
builder.Services.AddScoped<IGeoAnomalyStrategy, IsolatedVillageStrategy>();
builder.Services.AddScoped<IGeoAnomalyStrategy, StatisticalOutlierStrategy>();
builder.Services.AddScoped<IPopulationGrowthStrategy, IntervalGrowthStrategy>();
builder.Services.AddScoped<IPopulationGrowthStrategy, AnnualizedGrowthStrategy>();
builder.Services.AddScoped<Qaryati.Application.PopulationAnalytics.IPopulationAnalyticsService, PopulationAnalyticsService>();
builder.Services.AddScoped<IPopulationForecastService, PopulationForecastService>();
builder.Services.AddScoped<IPopulationForecastStrategy, LinearRegressionForecastStrategy>();
builder.Services.AddScoped<IPopulationForecastStrategy, ExponentialForecastStrategy>();
builder.Services.AddScoped<IPopulationDensityService, PopulationDensityService>();
builder.Services.AddScoped<IDensityYearStrategy, ExactYearDensityStrategy>();
builder.Services.AddScoped<IDensityYearStrategy, AsOfYearDensityStrategy>();
builder.Services.AddScoped<IHistoryTimelineService, HistoryTimelineService>();
builder.Services.AddScoped<ITimelineGroupingStrategy, DecadeTimelineStrategy>();
builder.Services.AddScoped<ITimelineGroupingStrategy, GapTimelineStrategy>();
builder.Services.AddScoped<HeritagePriorityScoringEngine>();
builder.Services.AddScoped<HeritagePrioritySensitivityAnalyzer>();
builder.Services.AddScoped<IHeritagePriorityService, HeritagePriorityService>();
builder.Services.AddScoped<IBackgroundJobService, BackgroundJobService>();
builder.Services.AddSingleton<IJobRetryPolicy, JobRetryPolicy>();
builder.Services.AddScoped<JobFailureHandler>();
builder.Services.AddScoped<IBackgroundJobHandler, BulkImportJobHandler>();
builder.Services.AddScoped<IBackgroundJobHandler, GovernorateAnalyticsJobHandler>();

var app = builder.Build();
app.UseExceptionHandler();
await IdentitySeeder.SeedAsync(app.Services);
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

public partial class Program { }
