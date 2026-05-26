using Microsoft.EntityFrameworkCore;
using UserService.Application.Common.Interfaces;
using UserService.Domain.Entities;
using UserService.Infrastructure.Persistence;

namespace UserService.Infrastructure.Repositories;

/// <summary>EF Core implementation of <see cref="IUserRepository"/>.</summary>
public class UserRepository(AppDbContext dbContext) : IUserRepository
{
    /// <inheritdoc />
    public Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken) =>
        dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Name == name, cancellationToken);

    /// <inheritdoc />
    public Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        dbContext.Users.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id, cancellationToken);

    /// <inheritdoc />
    public Task<bool> ExistsAsync(string name, CancellationToken cancellationToken) =>
        dbContext.Users.AnyAsync(u => u.Name == name, cancellationToken);

    /// <inheritdoc />
    public async Task<int> CreateAsync(
        User user,
        IReadOnlyList<string> favoriteCurrencyCodes,
        CancellationToken cancellationToken)
    {
        await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);

        dbContext.Users.Add(user);
        await dbContext.SaveChangesAsync(cancellationToken);

        if (favoriteCurrencyCodes.Count > 0)
        {
            var currencyIds = await dbContext.Currencies
                .Where(c => favoriteCurrencyCodes.Contains(c.Name))
                .Select(c => c.Id)
                .ToListAsync(cancellationToken);

            foreach (var currencyId in currencyIds)
            {
                dbContext.UserFavorites.Add(new UserFavorite
                {
                    UserId = user.Id,
                    CurrencyId = currencyId
                });
            }

            await dbContext.SaveChangesAsync(cancellationToken);
        }

        await transaction.CommitAsync(cancellationToken);
        return user.Id;
    }
}
