namespace UserService.Domain.Entities;

/// <summary>Many-to-many link between a <see cref="User"/> and a currency.</summary>
public class UserFavorite
{
    /// <summary>Foreign key to <see cref="User.Id"/>.</summary>
    public int UserId { get; set; }

    /// <summary>Foreign key to the <c>currency.id</c> column.</summary>
    public int CurrencyId { get; set; }

    /// <summary>Owning user navigation property.</summary>
    public User User { get; set; } = null!;
}
