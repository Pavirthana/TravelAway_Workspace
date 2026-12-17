using System;

namespace TravelAway.API.Services
{
    public sealed class BcryptPasswordService : IPasswordService
    {
        private const int WorkFactor = 11;

        public string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
            {
                throw new ArgumentException("Password cannot be empty.", nameof(password));
            }

            return BCrypt.Net.BCrypt.HashPassword(password, WorkFactor);
        }

        public bool VerifyPassword(string password, string passwordHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash))
            {
                return false;
            }

            // Only accept genuine BCrypt hashes; never perform plaintext comparisons
            if (!passwordHash.StartsWith("$2a$", StringComparison.Ordinal) &&
                !passwordHash.StartsWith("$2b$", StringComparison.Ordinal) &&
                !passwordHash.StartsWith("$2y$", StringComparison.Ordinal))
            {
                return false;
            }

            try
            {
                return BCrypt.Net.BCrypt.Verify(password, passwordHash);
            }
            catch
            {
                return false;
            }
        }
    }
}
