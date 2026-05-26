namespace UserService.Application.Common.Interfaces;

/// <summary>
/// Cross-context read access to the currency catalogue, used to validate
/// that a user is registering with known currency codes.
/// </summary>
public interface ICurrencyLookup
{
    /// <summary>
    /// Returns the subset of <paramref name="currencyCodes"/> that does not
    /// exist in the currency table.
    /// </summary>
    Task<IReadOnlyList<string>> GetMissingCurrencyCodesAsync(
        IReadOnlyList<string> currencyCodes,
        CancellationToken cancellationToken);
}
