using System.Security.Cryptography;

namespace PlumbixWS.Services
{
    /// <summary>
    /// Passwords are never saved. We save "salt:hash", and at login we hash the typed
    /// password with the same salt and compare. The random salt makes two users with
    /// the same password have different hashes.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const int Iterations = 100_000;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(ComputeHash(password, salt));
        }

        public static bool Verify(string password, string saved)
        {
            if (!IsHashed(saved))
                return false;

            string[] parts = saved.Split(':');
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            return CryptographicOperations.FixedTimeEquals(ComputeHash(password, salt), expected);
        }

        /// <summary>False for placeholders such as "hash1".</summary>
        public static bool IsHashed(string saved)
        {
            return saved.Contains(':');
        }

        private static byte[] ComputeHash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
        }
    }
}
