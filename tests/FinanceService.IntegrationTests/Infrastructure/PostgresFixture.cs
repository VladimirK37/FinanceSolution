using DbMigration.Migrations;
using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using Npgsql;
using Testcontainers.PostgreSql;

namespace FinanceService.IntegrationTests.Infrastructure;

public class PostgresFixture : IAsyncLifetime
{
    private readonly PostgreSqlContainer _container = new PostgreSqlBuilder()
        .WithImage("postgres:16-alpine")
        .WithDatabase("currency_exchange_test")
        .WithUsername("postgres")
        .WithPassword("postgres")
        .Build();

    public string ConnectionString { get; private set; } = string.Empty;

    public async Task InitializeAsync()
    {
        await _container.StartAsync();
        ConnectionString = _container.GetConnectionString();

        var services = new ServiceCollection()
            .AddFluentMigratorCore()
            .ConfigureRunner(rb => rb
                .AddPostgres()
                .WithGlobalConnectionString(ConnectionString)
                .ScanIn(typeof(CreateTables).Assembly).For.Migrations())
            .BuildServiceProvider();

        using var scope = services.CreateScope();
        scope.ServiceProvider.GetRequiredService<IMigrationRunner>().MigrateUp();

        await SeedDataAsync();
    }

    public Task DisposeAsync() => _container.DisposeAsync().AsTask();

    public async Task<int> GetFinanceUserIdAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();
        await using var command = new NpgsqlCommand("SELECT id FROM \"user\" WHERE name = 'finance_user'", connection);
        return Convert.ToInt32(await command.ExecuteScalarAsync());
    }

    private async Task SeedDataAsync()
    {
        await using var connection = new NpgsqlConnection(ConnectionString);
        await connection.OpenAsync();

        const string sql = """
            INSERT INTO currency (name, rate) VALUES ('USD', 90.5), ('EUR', 98.2)
            ON CONFLICT (name) DO NOTHING;

            INSERT INTO "user" (name, password) VALUES ('finance_user', 'hash')
            ON CONFLICT (name) DO NOTHING;

            INSERT INTO user_favorite (user_id, currency_id)
            SELECT u.id, c.id
            FROM "user" u
            CROSS JOIN currency c
            WHERE u.name = 'finance_user' AND c.name IN ('USD', 'EUR')
            ON CONFLICT DO NOTHING;
            """;

        await using var command = new NpgsqlCommand(sql, connection);
        await command.ExecuteNonQueryAsync();
    }
}
