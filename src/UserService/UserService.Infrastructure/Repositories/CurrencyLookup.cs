using Microsoft.EntityFrameworkCore;
using UserService.Application.Common.Interfaces;
using UserService.Infrastructure.Persistence;

namespace UserService.Infrastructure.Repositories;

/// <summary>EF Core implementation of <see cref="ICurrencyLookup"/>.</summary>
public class CurrencyLookup(AppDbContext dbContext) : ICurrencyLookup
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<string>> GetMissingCurrencyCodesAsync(
        IReadOnlyList<string> currencyCodes,
        CancellationToken cancellationToken)
    {
        if (currencyCodes.Count == 0)
            return [];

        var existing = await dbContext.Currencies
            .Where(c => currencyCodes.Contains(c.Name))
            .Select(c => c.Name)
            .ToListAsync(cancellationToken);

        return currencyCodes.Except(existing).ToList();
    }
}
