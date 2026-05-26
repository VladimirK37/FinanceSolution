namespace UserService.Application.Common.Interfaces;

/// <summary>
/// Hashes user passwords and verifies them against stored hashes.
/// </summary>
public interface IPasswordHasher
{
    /// <summary>Returns a salted hash of the supplied plain-text password.</summary>
    string Hash(string password);

    /// <summary>Returns <c>true</c> when <paramref name="password"/> matches <paramref name="hash"/>.</summary>
    bool Verify(string password, string hash);
}
