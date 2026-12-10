using System.Security.Cryptography;
using System.Text;

namespace StrongHub.Models;

/// <summary>
/// Turns a password into a hash, so the database never keeps the real password.
/// </summary>
public static class PasswordHasher
{
    /// <summary>Returns the SHA-256 hash of the text as a hexadecimal string.</summary>
    public static string Hash(string password)
    {
        byte[] bytes = Encoding.UTF8.GetBytes(password ?? "");
        byte[] hash = SHA256.HashData(bytes);
        return Convert.ToHexString(hash);
    }

    /// <summary>True if the typed password gives the same hash that is saved.</summary>
    public static bool Verify(string password, string savedHash)
    {
        return Hash(password) == savedHash;
    }
}
