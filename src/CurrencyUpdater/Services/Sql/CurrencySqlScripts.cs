namespace CurrencyUpdater.Services.Sql;

/// <summary>SQL scripts used by <see cref="CurrencyRepository"/>.</summary>
internal static class CurrencySqlScripts
{
    public const string Upsert = """
        INSERT INTO currency (name, rate)
        VALUES (@name, @rate)
        ON CONFLICT (name) DO UPDATE SET rate = EXCLUDED.rate;
        """;
}
