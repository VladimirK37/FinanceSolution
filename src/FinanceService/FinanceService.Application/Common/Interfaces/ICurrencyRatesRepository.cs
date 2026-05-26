using FinanceService.Application.Common.Models;

namespace FinanceService.Application.Common.Interfaces;

/// <summary>
/// Provides read access to currency rates for a specific user's favorites.
/// </summary>
public interface ICurrencyRatesRepository
{
    /// <summary>
    /// Returns currency rates for the user's favorite currencies, ordered by name.
    /// </summary>
    Task<IReadOnlyList<CurrencyRateDto>> GetFavoriteRatesByUserIdAsync(
        int userId,
        CancellationToken cancellationToken);
}
