using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Qaryati.Infrastructure.IntegrationTests;

public class MigrationTests
{
    [Fact]
    public async Task MigrateAsync_AppliesAllMigrations_InOrder()
    {
        await using var context = await TestDb.CreateContextAsync();

        var applied = await context.Database.GetAppliedMigrationsAsync();

        var expected = new[]
        {
            "20261026073818_InitialCreate",
            "20261026074633_AddUniqueVillageSlug",
            "20261027143605_AddIdentity",
            "20261028121141_FixVillageNameSource",
            "20261028185704_AddVillageImages"
        };

        Assert.Equal(expected, applied);
    }

    [Theory]
    [InlineData("Villages")]
    [InlineData("VillageNames")]
    [InlineData("PopulationRecords")]
    [InlineData("InformationSources")]
    [InlineData("VillageLocations")]
    [InlineData("VillageImages")]
    [InlineData("AspNetUsers")]
    [InlineData("AspNetRoles")]
    [InlineData("AspNetUserRoles")]
    [InlineData("AuditRecords")]
    public async Task MigratedDatabase_HasTable(string table)
    {
        await using var context = await TestDb.CreateContextAsync();
        var connection = context.Database.GetDbConnection();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();
        command.CommandText =
            "SELECT COUNT(*) FROM information_schema.tables WHERE table_schema = 'public' AND table_name = @name";
        var parameter = command.CreateParameter();
        parameter.ParameterName = "name";
        parameter.Value = table;
        command.Parameters.Add(parameter);

        var count = Convert.ToInt32(await command.ExecuteScalarAsync());

        Assert.Equal(1, count);
    }
}
