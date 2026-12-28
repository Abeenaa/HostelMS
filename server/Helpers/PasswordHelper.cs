using BCrypt.Net;

namespace HostelManagementSystem.Helpers;

/// <summary>
/// Helper class for password hashing and verification using BCrypt.
/// </summary>
public static class PasswordHelper
{
    /// <summary>
    /// Hashes a plain-text password using BCrypt with automatic salt generation.
    /// </summary>
    /// <param name="password">Plain-text password</param>
    /// <returns>Hashed password</returns>
    public static string HashPassword(string password)
    {
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);
    }
    
    /// <summary>
    /// Verifies a plain-text password against a hashed password.
    /// </summary>
    /// <param name="password">Plain-text password to verify</param>
    /// <param name="hashedPassword">Hashed password from database</param>
    /// <returns>True if password matches, false otherwise</returns>
    public static bool VerifyPassword(string password, string hashedPassword)
    {
        return BCrypt.Net.BCrypt.Verify(password, hashedPassword);
    }
}
