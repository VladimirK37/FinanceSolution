using CurrencyUpdater.Services.Sql;
using Npgsql;

namespace CurrencyUpdater.Services;

/// <summary>
/// Upserts currency rates retrieved from CBR into the <c>currency</c> table.
/// </summary>
public class CurrencyRepository(string connectionString)
{
    /// <summary>
    /// Inserts or updates the supplied currency rates by their ISO code.
    /// </summary>
    public async Task UpsertAsync(
        IReadOnlyList<(string Name, decimal Rate)> currencies,
        CancellationToken cancellationToken)
    {
        await using var connection = new NpgsqlConnection(connectionString);
        await connection.OpenAsync(cancellationToken);

        foreach (var (name, rate) in currencies)
        {
            await using var command = new NpgsqlCommand(CurrencySqlScripts.Upsert, connection);
            command.Parameters.AddWithValue("name", name);
            command.Parameters.AddWithValue("rate", rate);
            await command.ExecuteNonQueryAsync(cancellationToken);
        }
    }
}
