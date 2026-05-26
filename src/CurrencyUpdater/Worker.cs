using CurrencyUpdater.Options;
using CurrencyUpdater.Services;
using Microsoft.Extensions.Options;

namespace CurrencyUpdater;

/// <summary>
/// Background service that periodically pulls currency rates from the
/// Central Bank of Russia and upserts them into PostgreSQL.
/// </summary>
public class Worker(
    IHttpClientFactory httpClientFactory,
    CurrencyRepository repository,
    IOptions<CbrOptions> options,
    ILogger<Worker> logger) : BackgroundService
{
    private readonly CbrOptions _options = options.Value;

    /// <inheritdoc />
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await UpdateCurrenciesAsync(stoppingToken);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to update currencies from CBR");
            }

            await Task.Delay(TimeSpan.FromMinutes(_options.IntervalMinutes), stoppingToken);
        }
    }

    private async Task UpdateCurrenciesAsync(CancellationToken cancellationToken)
    {
        var client = httpClientFactory.CreateClient("cbr");
        var bytes = await client.GetByteArrayAsync(_options.Url, cancellationToken);
        var encoding = System.Text.Encoding.GetEncoding("windows-1251");
        var xml = encoding.GetString(bytes);
        var currencies = CbrCurrencyParser.Parse(xml);

        if (currencies.Count == 0)
        {
            logger.LogWarning("CBR returned no currencies");
            return;
        }

        await repository.UpsertAsync(currencies, cancellationToken);
        logger.LogInformation("Updated {Count} currencies from CBR", currencies.Count);
    }
}
