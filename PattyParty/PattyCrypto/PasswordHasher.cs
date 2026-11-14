using System;
using System.Security.Cryptography;
using System.Text;

namespace PattyCrypto
{
    /// <summary>
    /// LOCAL COMPONENT (DLL class library), developed by Dennis Gibson for CSE 445 Assignment 5.
    ///
    /// Salted SHA-256 password hashing for the Patty Party web application. The hash runs locally
    /// inside the web application (this DLL is referenced by the web project), so a password is
    /// never sent to a remote service in clear text, as the assignment requires.
    ///
    /// How it works:
    ///   1. A new random 16-byte salt is generated for every password.
    ///   2. The salt bytes and the UTF-8 bytes of the password are joined and hashed with SHA-256.
    ///   3. The stored value is "salt:hash", both parts Base64 encoded, for example
    ///      "q2v8m0Yc0x1Qe0bq1lJk0g==:3Jw1...=". This string is what goes into Member.xml / Staff.xml.
    ///   4. To check a login, VerifyPassword reads the salt back out of the stored value, hashes the
    ///      typed password with that same salt, and compares the two hashes.
    ///
    /// Because the salt is random, hashing the same password twice gives two different stored values,
    /// and both of them still verify. This stops two users with the same password from having the
    /// same entry in the XML file, and stops precomputed (rainbow table) lookups.
    /// </summary>
    public static class PasswordHasher
    {
        /// <summary>Number of random salt bytes generated per password.</summary>
        private const int SaltSize = 16;

        /// <summary>Character that separates the salt from the hash in the stored value.</summary>
        private const char Separator = ':';

        /// <summary>
        /// Hashes a password with a new random salt.
        /// </summary>
        /// <param name="password">Plain-text password. Must not be null or empty.</param>
        /// <returns>Stored value in the form "Base64(salt):Base64(SHA-256(salt + password))".</returns>
        /// <exception cref="ArgumentException">Thrown when the password is null or empty.</exception>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                throw new ArgumentException("Password must not be empty.", "password");
            }

            // Step 1: create a cryptographically random salt.
            byte[] salt = new byte[SaltSize];
            using (var rng = new RNGCryptoServiceProvider())
            {
                rng.GetBytes(salt);
            }

            // Steps 2 and 3: hash salt + password and store both parts.
            byte[] hash = ComputeHash(salt, password);
            return Convert.ToBase64String(salt) + Separator + Convert.ToBase64String(hash);
        }

        /// <summary>
        /// Checks a typed password against a stored value created by HashPassword.
        /// </summary>
        /// <param name="password">Password the user typed at login.</param>
        /// <param name="storedValue">Value read from the XML file ("salt:hash").</param>
        /// <returns>True if the password matches. False for a wrong password or a malformed stored value.</returns>
        public static bool VerifyPassword(string password, string storedValue)
        {
            if (string.IsNullOrEmpty(password) || string.IsNullOrEmpty(storedValue))
            {
                return false;
            }

            // Split the stored value back into its salt and hash parts.
            string[] parts = storedValue.Split(Separator);
            if (parts.Length != 2)
            {
                return false;
            }

            byte[] salt;
            byte[] expectedHash;
            try
            {
                salt = Convert.FromBase64String(parts[0]);
                expectedHash = Convert.FromBase64String(parts[1]);
            }
            catch (FormatException)
            {
                return false; // not valid Base64, so it was not produced by HashPassword
            }

            // Hash the typed password with the same salt and compare.
            byte[] actualHash = ComputeHash(salt, password);
            return ConstantTimeEquals(expectedHash, actualHash);
        }

        /// <summary>
        /// Computes SHA-256 over the salt bytes followed by the UTF-8 bytes of the password.
        /// </summary>
        /// <param name="salt">Salt bytes.</param>
        /// <param name="password">Plain-text password.</param>
        /// <returns>32-byte SHA-256 digest.</returns>
        private static byte[] ComputeHash(byte[] salt, string password)
        {
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            byte[] input = new byte[salt.Length + passwordBytes.Length];
            Buffer.BlockCopy(salt, 0, input, 0, salt.Length);
            Buffer.BlockCopy(passwordBytes, 0, input, salt.Length, passwordBytes.Length);

            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(input);
            }
        }

        /// <summary>
        /// Compares two byte arrays in time that does not depend on where they first differ,
        /// so response timing does not reveal how much of a hash matched.
        /// </summary>
        /// <param name="a">First array.</param>
        /// <param name="b">Second array.</param>
        /// <returns>True if both arrays have the same length and contents.</returns>
        private static bool ConstantTimeEquals(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length)
            {
                return false;
            }

            int difference = 0;
            for (int i = 0; i < a.Length; i++)
            {
                difference |= a[i] ^ b[i]; // stays 0 only if every byte matches
            }
            return difference == 0;
        }
    }
}
