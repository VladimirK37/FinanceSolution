namespace FinanceService.Infrastructure.Persistence;

/// <summary>
/// Read-only projection of the <c>user_favorite</c> table used by
/// <see cref="AppDbContext"/> to join user favorites with currencies.
/// </summary>
public class UserFavoriteReadModel
{
    /// <summary>Identifier of the user this favorite belongs to.</summary>
    public int UserId { get; set; }

    /// <summary>Identifier of the favorite currency.</summary>
    public int CurrencyId { get; set; }
}
