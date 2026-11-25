using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Data.Sqlite;
using Qaryati.Infrastructure.GoogleMaps.Clients;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.TestCommon;

public class QaryatiApiFactory : WebApplicationFactory<Program>
{
    public FakeGoogleRoutesClient RoutesClient { get; } = new();
    private readonly SqliteConnection _connection = new("Data Source=:memory:");

    public string ImageDirectory { get; } =
        Path.Combine(Path.GetTempPath(), "qaryati-test-images-" + Guid.NewGuid().ToString("N"));

    public const string AdminEmail = "admin@qaryati.test";
    public const string AdminPassword = "S3eded-admin!";

    public QaryatiApiFactory()
    {
        _connection.Open();
        var options = new DbContextOptionsBuilder<QaryatiDbContext>()
            .UseSqlite(_connection)
            .Options;
        using var context = new QaryatiDbContext(options);
        context.Database.EnsureCreated();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", AdminPassword);
        builder.UseSetting("Jwt:Key", "qaryati test signing key, definitely longer than 32 chars");
        builder.UseSetting("ConnectionStrings:QaryatiDatabase", "Data Source=:memory:");
        builder.UseSetting("GoogleMaps:RoutesApiUrl", "http://localhost:1/routes");
        builder.UseSetting("FileStorage:VillageImagesPath", ImageDirectory);

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions>();
            services.RemoveAll<DbContextOptions<QaryatiDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<QaryatiDbContext>>();
            services.RemoveAll<QaryatiDbContext>();
            services.AddDbContext<QaryatiDbContext>(options => options.UseSqlite(_connection));

            services.RemoveAll<IGoogleRoutesClient>();
            services.AddSingleton(RoutesClient);
            services.AddSingleton<IGoogleRoutesClient>(sp => sp.GetRequiredService<FakeGoogleRoutesClient>());
        });
    }

    public async Task ResetDataAsync()
    {
        var options = new DbContextOptionsBuilder<QaryatiDbContext>()
            .UseSqlite(_connection)
            .Options;
        await using var context = new QaryatiDbContext(options);
        await context.Database.ExecuteSqlRawAsync("""
            DELETE FROM "VillageImages";
            DELETE FROM "PopulationRecords";
            DELETE FROM "VillageNames";
            DELETE FROM "VillageLocations";
            DELETE FROM "InformationSources";
            DELETE FROM "Villages";
            DELETE FROM "HistoricalEvents";
            DELETE FROM "HeritageSites";
            """);

        await using var command = _connection.CreateCommand();
        command.CommandText = """
            DELETE FROM sqlite_sequence
            WHERE name IN (
                'VillageImages', 'PopulationRecords', 'VillageNames',
                'VillageLocations', 'InformationSources', 'Villages',
                'HistoricalEvents', 'HeritageSites'
            )
            """;
        await command.ExecuteNonQueryAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && Directory.Exists(ImageDirectory))
        {
            Directory.Delete(ImageDirectory, true);
        }

        if (disposing)
        {
            _connection.Dispose();
        }

        base.Dispose(disposing);
    }
}
