using System.Security.Cryptography;

namespace EnrollmentBusinessLogic
{
    // Passwords are never stored as typed. We store a salted hash in the form
    // "iterations.salt.hash" (salt and hash in Base64).
    internal static class PasswordHasher
    {
        private const int Iterations = 100000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        public static string Hash(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, HashSize);
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        // 8 random characters. Look-alikes (0/O, 1/l/I) are left out so it is easy to read out.
        public static string GenerateTemporaryPassword()
        {
            const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnpqrstuvwxyz23456789";

            char[] password = new char[8];
            for (int i = 0; i < password.Length; i++)
                password[i] = characters[RandomNumberGenerator.GetInt32(characters.Length)];

            return new string(password);
        }

        public static bool Verify(string password, string stored)
        {
            try
            {
                string[] parts = stored.Split('.');
                if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations))
                    return false;

                byte[] salt = Convert.FromBase64String(parts[1]);
                byte[] expected = Convert.FromBase64String(parts[2]);
                byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expected.Length);

                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
