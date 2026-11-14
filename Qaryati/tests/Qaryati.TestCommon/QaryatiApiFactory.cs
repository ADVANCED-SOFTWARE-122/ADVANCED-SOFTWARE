using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Npgsql;
using Qaryati.Infrastructure.GoogleMaps.Clients;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.TestCommon;

public class QaryatiApiFactory : WebApplicationFactory<Program>
{
    public FakeGoogleRoutesClient RoutesClient { get; } = new();

    public string ImageDirectory { get; } =
        Path.Combine(Path.GetTempPath(), "qaryati-test-images-" + Guid.NewGuid().ToString("N"));

    public const string AdminEmail = "admin@qaryati.test";
    public const string AdminPassword = "S3eded-admin!";

    public QaryatiApiFactory()
    {
        // the api never calls Migrate itself and the identity seeder runs before
        // anything else, so the schema has to exist before the server starts
        var options = new DbContextOptionsBuilder<QaryatiDbContext>()
            .UseNpgsql(QaryatiTestDb.ConnectionString)
            .Options;
        using var context = new QaryatiDbContext(options);
        context.Database.Migrate();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Development");

        // UseSetting instead of ConfigureAppConfiguration, the deferred host of
        // minimal hosting apps ignores the latter
        builder.UseSetting("SeedAdmin:Email", AdminEmail);
        builder.UseSetting("SeedAdmin:Password", AdminPassword);
        builder.UseSetting("Jwt:Key", "qaryati test signing key, definitely longer than 32 chars");
        builder.UseSetting("ConnectionStrings:QaryatiDatabase", QaryatiTestDb.ConnectionString);
        builder.UseSetting("GoogleMaps:RoutesApiUrl", "http://localhost:1/routes");
        builder.UseSetting("FileStorage:VillageImagesPath", ImageDirectory);

        builder.ConfigureServices(services =>
        {
            // keep google out of the tests, FakeGoogleRoutesClient decides what comes back
            services.RemoveAll<IGoogleRoutesClient>();
            services.AddSingleton(RoutesClient);
            services.AddSingleton<IGoogleRoutesClient>(sp => sp.GetRequiredService<FakeGoogleRoutesClient>());
        });
    }

    public async Task ResetDataAsync()
    {
        await using var connection = new NpgsqlConnection(QaryatiTestDb.ConnectionString);
        await connection.OpenAsync();
        await using var command = connection.CreateCommand();
        command.CommandText = """
            TRUNCATE "VillageImages", "PopulationRecords", "VillageNames",
                     "VillageLocations", "InformationSources", "Villages"
                     RESTART IDENTITY CASCADE
            """;
        await command.ExecuteNonQueryAsync();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && Directory.Exists(ImageDirectory))
        {
            Directory.Delete(ImageDirectory, true);
        }

        base.Dispose(disposing);
    }
}
