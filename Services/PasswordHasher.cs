using System.Security.Cryptography;

namespace SIMPEDAK.Services
{
    /// <summary>
    /// Utility hashing password menggunakan PBKDF2 (built-in .NET, tidak perlu NuGet tambahan).
    /// Memenuhi kebutuhan non-fungsional "Security" pada SKPL:
    /// "Keamanan data di dalam DBMS akan terjaga dengan adanya enkripsi password (Hashed)".
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const int Iterations = 100_000;
        private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA256;

        public static string Hash(string password)
        {
            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
            return $"{Convert.ToBase64String(salt)}.{Convert.ToBase64String(key)}";
        }

        public static bool Verify(string password, string hashed)
        {
            var parts = hashed.Split('.');
            if (parts.Length != 2) return false;

            try
            {
                var salt = Convert.FromBase64String(parts[0]);
                var key = Convert.FromBase64String(parts[1]);
                var keyToCheck = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, KeySize);
                return CryptographicOperations.FixedTimeEquals(key, keyToCheck);
            }
            catch
            {
                return false;
            }
        }
    }
}
