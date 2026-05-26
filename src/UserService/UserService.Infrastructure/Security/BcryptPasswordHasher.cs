using UserService.Application.Common.Interfaces;

namespace UserService.Infrastructure.Security;

/// <summary>BCrypt-based implementation of <see cref="IPasswordHasher"/>.</summary>
public class BcryptPasswordHasher : IPasswordHasher
{
    /// <inheritdoc />
    public string Hash(string password) => BCrypt.Net.BCrypt.HashPassword(password);

    /// <inheritdoc />
    public bool Verify(string password, string hash) => BCrypt.Net.BCrypt.Verify(password, hash);
}
