using System;
using System.Security.Cryptography;
using TaskManagement.Application.Interfaces;

namespace TaskManagement.Application.Security
{
    public class PasswordHasher : IPasswordHasher
    {
        private const int SaltSize = 32;
        private const int KeySize = 32;
        private const int Iterations = 100_000; // OWASP recommendation

        public string Hash(string password)
        {
            // generate salt
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            // hash password
            var hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                KeySize
            );

            // store as: iterations.salt.hash   (base64)
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public bool Verify(string password, string passwordHash)
        {
            var parts = passwordHash.Split('.');

            if (parts.Length != 3)
                return false;

            int iterations = int.Parse(parts[0]);
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] hash = Convert.FromBase64String(parts[2]);

            // hash the incoming password using the same salt & iterations
            byte[] incomingHash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                iterations,
                HashAlgorithmName.SHA256,
                hash.Length
            );

            // constant-time comparison
            return CryptographicOperations.FixedTimeEquals(hash, incomingHash);
        }
    }
}
