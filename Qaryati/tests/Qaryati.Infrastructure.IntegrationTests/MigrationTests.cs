using System.Reflection;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Migrations.Operations;
using Qaryati.Infrastructure.Persistence;

namespace Qaryati.Infrastructure.IntegrationTests;

public class MigrationTests
{
    private static IReadOnlyList<(string Id, Migration Migration)> Migrations() =>
        typeof(QaryatiDbContext).Assembly.GetTypes()
            .Where(type => typeof(Migration).IsAssignableFrom(type) && !type.IsAbstract)
            .Select(type => (Id: type.GetCustomAttribute<MigrationAttribute>()?.Id, Type: type))
            .Where(migration => migration.Id is not null)
            .OrderBy(migration => migration.Id, StringComparer.Ordinal)
            .Select(migration => (
                migration.Id!,
                (Migration)Activator.CreateInstance(migration.Type)!))
            .ToArray();


    [Fact]
    public void Migrations_AreDefined_InOrder()
    {
        var expected = new[]
        {
        "20261026073818_InitialCreate",
        "20261026074633_AddUniqueVillageSlug",
        "20261027143605_AddIdentity",
        "20261028121141_FixVillageNameSource",
        "20261028185704_AddVillageImages",
        "20261113161049_AddHistoricalEventSource",
        "20261125072930_ConfigureVillageRelationships",
        "20261202065704_AddGovernorateAnalyticsViews",
        "20261204105727_AddBackgroundJobs"
    };

        Assert.Equal(expected, Migrations().Select(migration => migration.Id));
    }


    [Theory]
    [InlineData("Villages")]
    [InlineData("VillageNames")]
    [InlineData("VillageRelationships")]
    [InlineData("PopulationRecords")]
    [InlineData("InformationSources")]
    [InlineData("VillageLocations")]
    [InlineData("VillageImages")]
    [InlineData("HistoricalEvents")]
    [InlineData("AspNetUsers")]
    [InlineData("AspNetRoles")]
    [InlineData("AspNetUserRoles")]
    [InlineData("AuditRecords")]
    public void Migrations_CreateExpectedTable(string table)
    {
        var operations = Migrations().SelectMany(migration => migration.Migration.UpOperations);

        Assert.Contains(operations, operation =>
            operation is CreateTableOperation createTable && createTable.Name == table);
    }

    [Fact]
    public void Migrations_DefineReversibleOperations()
    {
        Assert.All(Migrations(), migration => Assert.NotEmpty(migration.Migration.DownOperations));
    }

    [Fact]
    public void Migrations_DefineUniqueVillageSlugIndex()
    {
        var index = Migrations()
            .SelectMany(migration => migration.Migration.UpOperations)
            .OfType<CreateIndexOperation>()
            .Single(operation => operation.Name == "IX_Villages_Slug");

        Assert.Equal("Villages", index.Table);
        Assert.True(index.IsUnique);
    }

    [Fact]
    public void Migrations_DefineUniqueVillageRelationshipIndex()
    {
        var index = Migrations()
            .SelectMany(migration => migration.Migration.UpOperations)
            .OfType<CreateIndexOperation>()
            .Single(operation => operation.Name == "IX_VillageRelationships_VillageId_RelatedVillageId_Type");

        Assert.Equal(new[] { "VillageId", "RelatedVillageId", "Type" }, index.Columns);
        Assert.True(index.IsUnique);
    }
}
