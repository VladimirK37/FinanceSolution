using UserService.Domain.Entities;

namespace UserService.Application.Common.Interfaces;

/// <summary>Persistence abstraction for <see cref="User"/> aggregates.</summary>
public interface IUserRepository
{
    /// <summary>Loads a user by unique name, or <c>null</c> when missing.</summary>
    Task<User?> GetByNameAsync(string name, CancellationToken cancellationToken);

    /// <summary>Loads a user by primary key, or <c>null</c> when missing.</summary>
    Task<User?> GetByIdAsync(int id, CancellationToken cancellationToken);

    /// <summary>Returns <c>true</c> when a user with the supplied name already exists.</summary>
    Task<bool> ExistsAsync(string name, CancellationToken cancellationToken);

    /// <summary>
    /// Persists the user together with the resolved favorite currencies.
    /// The favorite codes must already be normalized to upper-case.
    /// </summary>
    Task<int> CreateAsync(
        User user,
        IReadOnlyList<string> favoriteCurrencyCodes,
        CancellationToken cancellationToken);
}
