namespace FinanceService.Domain.Entities;

/// <summary>Currency together with its current exchange rate against RUB.</summary>
public class Currency
{
    /// <summary>Database identifier.</summary>
    public int Id { get; set; }

    /// <summary>ISO currency code (e.g. <c>USD</c>).</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Exchange rate per one unit of this currency.</summary>
    public decimal Rate { get; set; }
}
