using System.Security.Cryptography;

namespace Core.Utilities.Security.Hashing
{
    public class HashingHelper
    {
        // PBKDF2 is deliberately slow, so a leaked table is much harder to brute-force than a single HMAC.
        private const int Iterations = 210_000;
        private const int SaltSize = 16;
        private const int HashSize = 64;

        public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            passwordSalt = RandomNumberGenerator.GetBytes(SaltSize);
            passwordHash = Hash(password, passwordSalt);
        }

        public static bool VerifyPasswordHash(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            return CryptographicOperations.FixedTimeEquals(Hash(password, passwordSalt), passwordHash);
        }

        private static byte[] Hash(string password, byte[] salt)
        {
            return Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA512, HashSize);
        }
    }
}
