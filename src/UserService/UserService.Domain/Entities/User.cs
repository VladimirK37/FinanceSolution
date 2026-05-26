namespace UserService.Domain.Entities;

/// <summary>Aggregate root representing an application user.</summary>
public class User
{
    /// <summary>Database identifier.</summary>
    public int Id { get; set; }

    /// <summary>Unique user name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>BCrypt-hashed password.</summary>
    public string PasswordHash { get; set; } = string.Empty;

    /// <summary>Favorite currencies subscribed to by the user.</summary>
    public ICollection<UserFavorite> Favorites { get; set; } = new List<UserFavorite>();
}
