using System;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace SistemaEscolarModerno
{
    public static class Security
    {
        private const int SaltSize = 16;    
        private const int KeySize = 32;     
        private const int Iter = 100_000;

        private static readonly Regex RxUser = new(@"^[A-Za-z0-9_.-]{1,20}$", RegexOptions.Compiled);
        private static readonly Regex RxPwd =
            new(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^A-Za-z0-9]).{8,20}$", RegexOptions.Compiled);

        public static bool IsValidUsername(string username) => RxUser.IsMatch(username ?? "");
        public static bool IsStrongPassword(string password) => RxPwd.IsMatch(password ?? "");

        public static string HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            var salt = new byte[SaltSize];
            rng.GetBytes(salt);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iter, HashAlgorithmName.SHA256);
            var key = pbkdf2.GetBytes(KeySize);

            return $"PBKDF2|{Iter}|{Convert.ToBase64String(salt)}|{Convert.ToBase64String(key)}";
        }

        public static bool VerifyPassword(string password, string stored)
        {
            if (string.IsNullOrWhiteSpace(stored)) return false;
            var parts = stored.Split('|');
            if (parts.Length != 4 || parts[0] != "PBKDF2") return false;

            int iter = int.Parse(parts[1]);
            var salt = Convert.FromBase64String(parts[2]);
            var hash = Convert.FromBase64String(parts[3]);

            using var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iter, HashAlgorithmName.SHA256);
            var candidate = pbkdf2.GetBytes(hash.Length);

            return CryptographicOperations.FixedTimeEquals(candidate, hash);
        }

        public static bool IsHashed(string storedPwd) =>
            !string.IsNullOrEmpty(storedPwd) && storedPwd.StartsWith("PBKDF2|", StringComparison.Ordinal);
    }
}
