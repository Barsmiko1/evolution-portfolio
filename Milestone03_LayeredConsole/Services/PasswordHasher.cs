using System.Security.Cryptography;

namespace Milestone03_LayeredConsole.Services
{
    // Turns a password into a hash, so the real password is never saved.
    // It uses PBKDF2 with SHA256 (Rfc2898DeriveBytes.Pbkdf2 from .NET).
    // 600 000 iterations is the number recommended by the OWASP Password Storage Cheat Sheet.
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;
    }
}
