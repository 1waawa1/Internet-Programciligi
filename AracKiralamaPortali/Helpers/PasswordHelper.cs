using System.Security.Cryptography;

namespace AracKiralamaPortali.Helpers
{
    // Şifreler veritabanına açık metin olarak yazılmaz.
    // Her şifre için rastgele bir "salt" üretilir ve şifre PBKDF2 (SHA256, 100.000 tekrar) ile hash'lenir.
    // Veritabanında "salt.hash" biçiminde saklanır. Giriş sırasında aynı işlem tekrar yapılıp karşılaştırılır.
    public static class PasswordHelper
    {
        private const int Iterations = 100000;

        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(salt) + "." + Convert.ToBase64String(hash);
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrEmpty(storedHash) || !storedHash.Contains('.'))
                return false;

            var parts = storedHash.Split('.');
            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] expected = Convert.FromBase64String(parts[1]);
            byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }
    }
}
