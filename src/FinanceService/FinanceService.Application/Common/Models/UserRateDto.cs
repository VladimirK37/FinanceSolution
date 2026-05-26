namespace FinanceService.Application.Common.Models;

/// <summary>
/// Currency exchange rate exposed to API consumers.
/// </summary>
/// <param name="Name">ISO currency code.</param>
/// <param name="Rate">Exchange rate against the base currency (RUB).</param>
public record UserRateDto(string Name, decimal Rate);
