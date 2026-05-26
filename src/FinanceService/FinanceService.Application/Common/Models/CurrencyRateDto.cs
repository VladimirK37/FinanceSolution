namespace FinanceService.Application.Common.Models;

/// <summary>
/// Currency exchange rate returned from the persistence layer.
/// </summary>
/// <param name="Name">ISO currency code.</param>
/// <param name="Rate">Exchange rate against the base currency (RUB).</param>
public record CurrencyRateDto(string Name, decimal Rate);
