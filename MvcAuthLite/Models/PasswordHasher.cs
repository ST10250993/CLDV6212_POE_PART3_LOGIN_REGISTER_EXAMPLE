using System.Security.Cryptography;


namespace MvcAuthLite.Models
{
    public static class PasswordHasher
    {
        private const int SaltSize = 16; // 128-bit
        private const int KeySize = 32; // 256-bit
        private const int Iterations = 100_000; // adjust up for production


        public static (byte[] hash, byte[] salt) HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
            return (hash, salt);
        }


        public static bool Verify(string password, byte[] hash, byte[] salt)
        {
            byte[] attempt = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, KeySize);
            return CryptographicOperations.FixedTimeEquals(attempt, hash);
        }

        internal static bool VerifyPassword(string password, byte[] passwordHash, byte[] passwordSalt)
        {
            throw new NotImplementedException();
        }
    }
}