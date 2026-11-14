using Npgsql;

namespace Qaryati.TestCommon;

// one empty database per test run, shared by everything in the collection
public static class QaryatiTestDb
{
    public static string ConnectionString { get; } = CreateDatabase();

    private static string CreateDatabase()
    {
        var server = Environment.GetEnvironmentVariable("QARYATI_TEST_PG");
        if (string.IsNullOrWhiteSpace(server))
        {
            throw new InvalidOperationException(
                "QARYATI_TEST_PG is not set, point it at a postgres server you can create databases on. " +
                "Example: Host=localhost;Port=5432;Username=postgres;Password=postgres");
        }

        var builder = new NpgsqlConnectionStringBuilder(server)
        {
            Database = $"qaryati_tests_{DateTime.UtcNow:yyyyMMdd_HHmmss}_{Random.Shared.Next(1000, 9999)}"
        };

        using var connection = new NpgsqlConnection(server);
        connection.Open();
        using var command = connection.CreateCommand();
        command.CommandText = $"CREATE DATABASE \"{builder.Database}\"";
        command.ExecuteNonQuery();

        return builder.ConnectionString;
    }
}
