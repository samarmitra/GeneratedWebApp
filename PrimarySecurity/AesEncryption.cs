using System;
using System.Data;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace PrimarySecurity
{
    public static class AesEncryption
    {
        private const int _zeroInt = 0;
        private const int _oneInt = 1;
        private const int _eightInt = 8;

        private const int Pbkdf2Iterations = 10000;

        private const int BlockSize = 128;
        private const int KeySize = 256;
        private const int SaltSize = 64;

        private const long _nullLong = -1;

        private static readonly Encoding UrlEncoding = Encoding.UTF8;

        #region Uses - Auto-Login
        public static bool AutoLoginDecrypt(string encryptedText, out long personId)
        {
            using (DataTable dataTable = SecurityKey.GetAutoLogin())
            {
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    string encryptionKeyString = dataTable.Rows[0]["EncryptionKey"].ToString();
                    string authenticationKeyString = dataTable.Rows[0]["AuthenticationKey"].ToString();

                    byte[] encryptionKey = Convert.FromBase64String(encryptionKeyString);
                    byte[] authenticationKey = Convert.FromBase64String(authenticationKeyString);

                    string plainText = string.Empty;
                    byte[] plainBytes = Convert.FromBase64String(encryptedText);
                    byte[] encryptedBytes = GZipDecompress(plainBytes);
                    if (Decrypt(encryptedBytes, encryptionKey, authenticationKey, out plainText))
                    {
                        return long.TryParse(plainText, out personId);
                    }
                }
            }

            personId = _nullLong;
            return false;
        }

        public static bool AutoLoginDecryptUrl(string encryptedText, out long personId)
        {
            encryptedText = UrlDecode(encryptedText);
            return AutoLoginDecrypt(encryptedText, out personId);
        }

        public static string AutoLoginEncrypt(long personId, TimeSpan expiration)
        {
            using (DataTable dataTable = SecurityKey.GetAutoLogin())
            {
                if (dataTable != null && dataTable.Rows.Count > _zeroInt)
                {
                    string encryptionKeyString = dataTable.Rows[_zeroInt]["EncryptionKey"].ToString();
                    string authenticationKeyString = dataTable.Rows[_zeroInt]["AuthenticationKey"].ToString();

                    byte[] encryptionKey = Convert.FromBase64String(encryptionKeyString);
                    byte[] authenticationKey = Convert.FromBase64String(authenticationKeyString);

                    byte[] encryptedBytes = Encrypt(personId.ToString(), expiration, encryptionKey, authenticationKey);
                    byte[] compressedEncryptedBytes = GZipCompress(encryptedBytes);

                    return Convert.ToBase64String(compressedEncryptedBytes);
                }
            }

            return string.Empty;
        }

        public static string AutoLoginEncryptUrl(long personId, TimeSpan expiration)
        {
            string encryptedText = AutoLoginEncrypt(personId, expiration);
            return UrlEncode(encryptedText);
        }
        #endregion

        #region Uses - Password Reset
        public static bool PasswordResetDecrypt(string encryptedText, out long personId)
        {
            using (DataTable dataTable = SecurityKey.GetPasswordReset())
            {
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    string encryptionKeyString = dataTable.Rows[0]["EncryptionKey"].ToString();
                    string authenticationKeyString = dataTable.Rows[0]["AuthenticationKey"].ToString();

                    byte[] encryptionKey = Convert.FromBase64String(encryptionKeyString);
                    byte[] authenticationKey = Convert.FromBase64String(authenticationKeyString);

                    string plainText = string.Empty;
                    byte[] plainBytes = Convert.FromBase64String(encryptedText);
                    byte[] encryptedBytes = GZipDecompress(plainBytes);
                    if (Decrypt(encryptedBytes, encryptionKey, authenticationKey, out plainText))
                    {
                        return long.TryParse(plainText, out personId);
                    }
                }
            }

            personId = _nullLong;
            return false;
        }

        public static bool PasswordResetDecryptUrl(string encryptedText, out long personId)
        {
            encryptedText = UrlDecode(encryptedText);
            return PasswordResetDecrypt(encryptedText, out personId);
        }

        public static string PasswordResetEncrypt(long personId, TimeSpan expiration)
        {
            using (DataTable dataTable = SecurityKey.GetPasswordReset())
            {
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    string encryptionKeyString = dataTable.Rows[0]["EncryptionKey"].ToString();
                    string authenticationKeyString = dataTable.Rows[0]["AuthenticationKey"].ToString();

                    byte[] encryptionKey = Convert.FromBase64String(encryptionKeyString);
                    byte[] authenticationKey = Convert.FromBase64String(authenticationKeyString);

                    byte[] encryptedBytes = Encrypt(personId.ToString(), expiration, encryptionKey, authenticationKey);
                    byte[] compressedEncryptedBytes = GZipCompress(encryptedBytes);

                    return Convert.ToBase64String(compressedEncryptedBytes);
                }
            }

            return string.Empty;
        }

        public static string PasswordResetEncryptUrl(long personId, TimeSpan expiration)
        {
            string encryptedText = PasswordResetEncrypt(personId, expiration);
            return UrlEncode(encryptedText);
        }
        #endregion

        #region Uses - Miscellaneous
        public static string MiscellaneousDecrypt(string encryptedText)
        {
            using (DataTable dataTable = SecurityKey.GetPasswordReset())
            {
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    string encryptionKeyString = dataTable.Rows[0]["EncryptionKey"].ToString();
                    string authenticationKeyString = dataTable.Rows[0]["AuthenticationKey"].ToString();

                    byte[] encryptionKey = Convert.FromBase64String(encryptionKeyString);
                    byte[] authenticationKey = Convert.FromBase64String(authenticationKeyString);

                    byte[] plainBytes = Convert.FromBase64String(encryptedText);
                    byte[] encryptedBytes = GZipDecompress(plainBytes);
                    return Decrypt(encryptedBytes, encryptionKey, authenticationKey);
                }
            }

            return string.Empty;
        }

        public static string MiscellaneousDecryptUrl(string encryptedText)
        {
            encryptedText = UrlDecode(encryptedText);
            return MiscellaneousDecrypt(encryptedText);
        }

        public static string MiscellaneousEncrypt(string plainText)
        {
            using (DataTable dataTable = SecurityKey.GetPasswordReset())
            {
                if (dataTable != null && dataTable.Rows.Count > 0)
                {
                    string encryptionKeyString = dataTable.Rows[0]["EncryptionKey"].ToString();
                    string authenticationKeyString = dataTable.Rows[0]["AuthenticationKey"].ToString();

                    byte[] encryptionKey = Convert.FromBase64String(encryptionKeyString);
                    byte[] authenticationKey = Convert.FromBase64String(authenticationKeyString);

                    byte[] encryptedBytes = Encrypt(plainText, encryptionKey, authenticationKey);
                    byte[] compressedEncryptedBytes = GZipCompress(encryptedBytes);

                    return Convert.ToBase64String(compressedEncryptedBytes);
                }
            }

            return string.Empty;
        }

        public static string MiscellaneousEncryptUrl(string plainText)
        {
            string encryptedText = MiscellaneousEncrypt(plainText);
            return UrlEncode(encryptedText);
        }
        #endregion

        #region New Symmetric Encryption
        private static void CreateKeys(out byte[] cryptKey, out byte[] macKey)
        {
            byte[] passwordBytes = new byte[KeySize / _eightInt];
            FillBytes(passwordBytes);

            byte[] keySalt = new byte[SaltSize / _eightInt];
            FillBytes(keySalt);
            Rfc2898DeriveBytes rfcKey = new Rfc2898DeriveBytes(passwordBytes, keySalt, Pbkdf2Iterations);
            cryptKey = rfcKey.GetBytes(KeySize / _eightInt);

            byte[] macSalt = new byte[SaltSize / _eightInt];
            FillBytes(macSalt);
            Rfc2898DeriveBytes rfcMac = new Rfc2898DeriveBytes(passwordBytes, macSalt, Pbkdf2Iterations);
            macKey = rfcMac.GetBytes(KeySize / _eightInt);
        }

        private static byte[] Encrypt(string plainText, byte[] cryptKey, byte[] macKey)
        {
            byte[] cryptIv = null;

            byte[] passwordBytes = new byte[KeySize / _eightInt];
            FillBytes(passwordBytes);

            byte[] ivSalt = new byte[SaltSize / _eightInt];
            FillBytes(ivSalt);
            Rfc2898DeriveBytes rfcIv = new Rfc2898DeriveBytes(passwordBytes, ivSalt, Pbkdf2Iterations);
            cryptIv = rfcIv.GetBytes(BlockSize / _eightInt);

            return Encrypt(plainText, cryptKey, cryptIv, macKey);
        }

        private static byte[] Encrypt(string plainText, TimeSpan expiration, byte[] cryptKey, byte[] macKey)
        {
            DateTime expirationDate = DateTime.UtcNow + expiration;

            string message = plainText + "\t" + expirationDate.ToString();

            return Encrypt(message, cryptKey, macKey);
        }

        private static byte[] Encrypt(string plainText, byte[] cryptKey, byte[] cryptIv, byte[] macKey)
        {
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            byte[] encryptedBytes;
            using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider() { KeySize = KeySize, BlockSize = BlockSize, Mode = CipherMode.CBC, Padding = PaddingMode.PKCS7 })
            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (ICryptoTransform iCryptoTransform = aesCryptoServiceProvider.CreateEncryptor(cryptKey, cryptIv))
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, iCryptoTransform, CryptoStreamMode.Write))
                {
                    cryptoStream.Write(plainBytes, _zeroInt, plainBytes.Length);
                }
                encryptedBytes = memoryStream.ToArray();
            }

            using (MemoryStream memoryStream = new MemoryStream())
            {
                memoryStream.Write(cryptIv, _zeroInt, cryptIv.Length);
                memoryStream.Write(encryptedBytes, _zeroInt, encryptedBytes.Length);
                memoryStream.Flush();

                byte[] sentTag = null;
                using (HMACSHA512 hmacSha512 = new HMACSHA512(macKey))
                {
                    sentTag = hmacSha512.ComputeHash(memoryStream.ToArray());
                }

                memoryStream.Write(sentTag, _zeroInt, sentTag.Length);
                memoryStream.Flush();

                return memoryStream.ToArray();
            }
        }

        private static string Decrypt(byte[] encryptedBytes, byte[] cryptKey, byte[] macKey)
        {
            byte[] sentTag, calcTag;
            using (HMACSHA512 hmacSha512 = new HMACSHA512(macKey))
            {
                sentTag = new byte[hmacSha512.HashSize / _eightInt];
                calcTag = hmacSha512.ComputeHash(encryptedBytes, _zeroInt, encryptedBytes.Length - sentTag.Length);
            }

            Array.Copy(encryptedBytes, encryptedBytes.Length - sentTag.Length, sentTag, _zeroInt, sentTag.Length);

            for (int i = _zeroInt; i < sentTag.Length; i++)
            {
                if ((sentTag[i] ^ calcTag[i]) == _oneInt)
                {
                    return null;
                }
            }

            byte[] cryptIv = new byte[BlockSize / _eightInt];
            Array.Copy(encryptedBytes, _zeroInt, cryptIv, _zeroInt, cryptIv.Length);

            using (AesCryptoServiceProvider aesCryptoServiceProvider = new AesCryptoServiceProvider() { KeySize = KeySize, BlockSize = BlockSize, Mode = CipherMode.CBC, Padding = PaddingMode.PKCS7 })
            using (ICryptoTransform iCryptoTransform = aesCryptoServiceProvider.CreateDecryptor(cryptKey, cryptIv))
            using (MemoryStream memoryStream = new MemoryStream())
            {
                using (CryptoStream cryptoStream = new CryptoStream(memoryStream, iCryptoTransform, CryptoStreamMode.Write))
                {
                    cryptoStream.Write(encryptedBytes, cryptIv.Length, encryptedBytes.Length - cryptIv.Length - sentTag.Length);
                }

                return Encoding.UTF8.GetString(memoryStream.ToArray());
            }
        }

        private static bool Decrypt(byte[] encryptedBytes, byte[] cryptKey, byte[] macKey, out string plainText)
        {
            plainText = string.Empty;
            string message = Decrypt(encryptedBytes, cryptKey, macKey);
            string[] messageParts = message.Split('\t');
            string expirationValue = string.Empty;

            try
            {
                expirationValue = messageParts[_oneInt];
            }
            catch (ArgumentOutOfRangeException) { return false; }

            DateTime expiration = !string.IsNullOrEmpty(expirationValue) && DateTime.TryParse(expirationValue, out expiration) ? expiration : default(DateTime);
            if (DateTime.Compare(DateTime.UtcNow, expiration) <= _zeroInt)
            {
                try
                {
                    plainText = messageParts[_zeroInt];
                }
                catch (ArgumentOutOfRangeException) { return false; }
                return true;
            }

            return false;
        }
        #endregion

        #region Secure Random Number Generator
        internal static void FillBytes(byte[] bytes)
        {
            RandomNumberGenerator randomNumberGenerator = RandomNumberGenerator.Create();
            randomNumberGenerator.GetBytes(bytes);
        }
        #endregion

        #region GZip Compression
        private static byte[] GZipCompress(byte[] contentBytes)
        {
            if (contentBytes != null && contentBytes.Length > _zeroInt)
            {
                try
                {
                    using (MemoryStream memoryStream = new MemoryStream())
                    {
                        using (GZipStream gZipStream = new GZipStream(memoryStream, CompressionMode.Compress, false))
                        {
                            gZipStream.Write(contentBytes, _zeroInt, contentBytes.Length);
                        }
                        return memoryStream.ToArray();
                    }
                }
                catch (NotSupportedException) { }
                catch (InvalidOperationException) { }
            }

            return null;
        }

        private static byte[] GZipDecompress(byte[] contentBytes)
        {
            if (contentBytes != null && contentBytes.Length > 0)
            {
                try
                {
                    using (MemoryStream memoryStreamRead = new MemoryStream(contentBytes))
                    using (GZipStream gZipStream = new GZipStream(memoryStreamRead, CompressionMode.Decompress))
                    {
                        const int size = 4096;
                        byte[] buffer = new byte[size];
                        using (MemoryStream memoryStreamWrite = new MemoryStream())
                        {
                            int count = 0;
                            do
                            {
                                count = gZipStream.Read(buffer, 0, size);
                                if (count > 0)
                                {
                                    memoryStreamWrite.Write(buffer, 0, count);
                                }
                            } while (count > 0);
                            return memoryStreamWrite.ToArray();
                        }
                    }
                }
                catch (InvalidDataException) { }
                catch (IOException) { }
                catch (NotSupportedException) { }
            }

            return null;
        }
        #endregion

        #region Url Coding
        private static string UrlDecode(string encryptedText)
        {
            return HttpUtility.UrlDecode(encryptedText, UrlEncoding);
        }

        private static string UrlEncode(string encryptedText)
        {
            return HttpUtility.UrlEncode(encryptedText, UrlEncoding);
        }
        #endregion
    }
}
