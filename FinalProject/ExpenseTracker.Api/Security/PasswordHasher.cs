using System.Security.Cryptography;

namespace ExpenseTracker.Api.Security
{
    // Turns a password into a hash, so the real password is never saved.
    // PBKDF2 with SHA256 and 600 000 iterations (OWASP Password Storage Cheat Sheet),
    // and a new random salt for every user.
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 600000;

        // Makes a new random salt.
        public static string CreateSalt()
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            return Convert.ToBase64String(salt);
        }

        // Makes the hash of the password with the given salt.
        public static string HashPassword(string password, string salt)
        {
            byte[] saltBytes = Convert.FromBase64String(salt);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, saltBytes, Iterations, HashAlgorithmName.SHA256, HashSize);
            return Convert.ToBase64String(hash);
        }

        // Checks the typed password against the saved hash.
        // FixedTimeEquals takes the same time for every input, so it gives no hints to attackers.
        public static bool CheckPassword(string password, string salt, string savedHash)
        {
            byte[] newHash = Convert.FromBase64String(HashPassword(password, salt));
            byte[] oldHash = Convert.FromBase64String(savedHash);
            return CryptographicOperations.FixedTimeEquals(newHash, oldHash);
        }
    }
}
