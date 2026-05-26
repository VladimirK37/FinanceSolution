using FinanceService.Application.Common.Interfaces;
using FinanceService.Application.Common.Models;
using FinanceService.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace FinanceService.Infrastructure.Repositories;

/// <summary>EF Core implementation of <see cref="ICurrencyRatesRepository"/>.</summary>
public class CurrencyRatesRepository(AppDbContext dbContext) : ICurrencyRatesRepository
{
    /// <inheritdoc />
    public async Task<IReadOnlyList<CurrencyRateDto>> GetFavoriteRatesByUserIdAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var rates = await dbContext.UserFavorites
            .AsNoTracking()
            .Where(uf => uf.UserId == userId)
            .Join(dbContext.Currencies,
                  uf => uf.CurrencyId,
                  c => c.Id,
                  (_, c) => new { c.Name, c.Rate })
            .OrderBy(r => r.Name)
            .Select(r => new CurrencyRateDto(r.Name, r.Rate))
            .ToListAsync(cancellationToken);

        return rates;
    }
}
