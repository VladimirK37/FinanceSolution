namespace UserService.Infrastructure.Persistence;

/// <summary>
/// Read-only projection of the <c>currency</c> table used by
/// <see cref="AppDbContext"/> to validate favorite currency codes during
/// user registration. Owned by the FinanceService bounded context.
/// </summary>
public class CurrencyReadModel
{
    /// <summary>Database identifier of the currency.</summary>
    public int Id { get; set; }

    /// <summary>ISO currency code (e.g. <c>USD</c>).</summary>
    public string Name { get; set; } = string.Empty;
}
