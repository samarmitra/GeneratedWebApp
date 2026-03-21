using System;
using System.Security.Cryptography;

namespace PrimarySecurity
{
    public static class PasswordHash
    {
        private const int _zeroInt = 0;

        private const int SaltByteSize = 64;
        private const int HashByteSize = 64;
        private const int Pbkdf2Iterations = 10000;

        /// <summary>
        /// Uses a one-way hash just for passwords into a base 64 string.
        /// </summary>
        /// <param name="password">Plain text password.</param>
        /// <returns>The hash of the password.</returns>
        public static string HashPassword(string password)
        {
            if (string.IsNullOrEmpty(password))
            {
                return string.Empty;
            }

            byte[] saltBytes = new byte[SaltByteSize];
            RNGCryptoServiceProvider rngCsp = new RNGCryptoServiceProvider();
            try
            {
                rngCsp.GetBytes(saltBytes);
            }
            catch (CryptographicException) { return string.Empty; }

            byte[] hashBytes = GetPbkdf2Bytes(password, saltBytes, Pbkdf2Iterations, HashByteSize);

            byte[] saltHashBytes = new byte[SaltByteSize + HashByteSize];
            Array.Copy(saltBytes, _zeroInt, saltHashBytes, _zeroInt, SaltByteSize);
            Array.Copy(hashBytes, _zeroInt, saltHashBytes, SaltByteSize, HashByteSize);

            return Convert.ToBase64String(saltHashBytes);
        }

        /// <summary>
        /// Hashes the password.
        /// </summary>
        /// <param name="password">Plain text password.</param>
        /// <param name="salt">The salt that gets stored with the password.</param>
        /// <param name="iterations">The number of iterations for the hashing operation.</param>
        /// <param name="outputBytes">The size of the byte array output.</param>
        /// <returns>The byte array of the hash.</returns>
        private static byte[] GetPbkdf2Bytes(string password, byte[] salt, int iterations, int outputBytes)
        {
            Rfc2898DeriveBytes rfc2898 = new Rfc2898DeriveBytes(password, salt);
            rfc2898.IterationCount = iterations;
            return rfc2898.GetBytes(outputBytes);
        }

        /// <summary>
        /// Validates a password by hashing the incoming password and comparing it to the stored hash.
        /// </summary>
        /// <param name="password">Plain text password.</param>
        /// <param name="storedHashSalt">The stored password hash.</param>
        /// <returns>Returns true or false if the password is valid.</returns>
        public static bool ValidatePasswordHash(string password, string storedHashSalt)
        {
            if (string.IsNullOrEmpty(password))
            {
                return false;
            }

            byte[] storedHashSaltBytes = Convert.FromBase64String(storedHashSalt);
            byte[] storedHashBytes = new byte[SaltByteSize];
            byte[] storedSaltBytes = new byte[HashByteSize];
            Array.Copy(storedHashSaltBytes, _zeroInt, storedSaltBytes, _zeroInt, SaltByteSize);
            Array.Copy(storedHashSaltBytes, SaltByteSize, storedHashBytes, _zeroInt, HashByteSize);

            byte[] hashBytes = GetPbkdf2Bytes(password, storedSaltBytes, Pbkdf2Iterations, HashByteSize);

            return SlowEquals(hashBytes, storedHashBytes);
        }

        /// <summary>
        /// Compares the password hash bytes.
        /// </summary>
        /// <param name="a">One hash.</param>
        /// <param name="b">Another hash.</param>
        /// <returns>Returns true or false depending on if the hashes are identical.</returns>
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            var diff = (uint)a.Length ^ (uint)b.Length;
            for (int i = _zeroInt; i < a.Length && i < b.Length; i++)
            {
                diff |= (uint)(a[i] ^ b[i]);
            }
            return diff == _zeroInt;
        }
    }
}
