using Microsoft.EntityFrameworkCore;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.IntegrationTests;

internal static class TestDb
{
    private static readonly SemaphoreSlim MigrationLock = new(1, 1);
    private static bool _migrated;

    public static async Task<QaryatiDbContext> CreateContextAsync()
    {
        await EnsureMigratedAsync();

        return new QaryatiDbContext(Options());
    }

    public static async Task EnsureMigratedAsync()
    {
        if (_migrated) return;

        await MigrationLock.WaitAsync();
        try
        {
            if (_migrated) return;

            await using var context = new QaryatiDbContext(Options());
            await context.Database.MigrateAsync();
            _migrated = true;
        }
        finally
        {
            MigrationLock.Release();
        }
    }

    private static DbContextOptions<QaryatiDbContext> Options() =>
        new DbContextOptionsBuilder<QaryatiDbContext>()
            .UseNpgsql(Qaryati.TestCommon.QaryatiTestDb.ConnectionString)
            .Options;
}
