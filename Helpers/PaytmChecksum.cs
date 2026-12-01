using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace FossTech.Helpers
{
    public class PaytmChecksum
    {
        private static readonly string IvString = "@@@@&&&&####$$$$";

        public static string Encrypt(string input, string key)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = Encoding.ASCII.GetBytes(IvString);

            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 128;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = keyBytes;
                aes.IV = ivBytes;

                using (var encryptor = aes.CreateEncryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream())
                {
                    using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                    {
                        byte[] inputBytes = Encoding.UTF8.GetBytes(input);
                        cs.Write(inputBytes, 0, inputBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        public static string Decrypt(string encrypted, string key)
        {
            if (string.IsNullOrEmpty(encrypted)) return string.Empty;
            byte[] keyBytes = Encoding.UTF8.GetBytes(key);
            byte[] ivBytes = Encoding.ASCII.GetBytes(IvString);
            byte[] cipherBytes = Convert.FromBase64String(encrypted);

            using (Aes aes = Aes.Create())
            {
                aes.KeySize = 128;
                aes.BlockSize = 128;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;
                aes.Key = keyBytes;
                aes.IV = ivBytes;

                using (var decryptor = aes.CreateDecryptor(aes.Key, aes.IV))
                using (var ms = new MemoryStream(cipherBytes))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var reader = new StreamReader(cs, Encoding.UTF8))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        public static string GenerateSignature(string body, string key)
        {
            string salt = GenerateRandomString(4);
            return CalculateChecksum(body, key, salt);
        }

        public static string GenerateSignature(Dictionary<string, string> parameters, string key)
        {
            string paramString = GetStringByParams(parameters);
            return GenerateSignature(paramString, key);
        }

        public static bool VerifySignature(string body, string key, string checksum)
        {
            if (string.IsNullOrEmpty(checksum)) return false;
            try
            {
                string decrypted = Decrypt(checksum, key);
                if (string.IsNullOrEmpty(decrypted) || decrypted.Length < 4) return false;

                string salt = decrypted.Substring(decrypted.Length - 4);
                string expectedHash = decrypted.Substring(0, decrypted.Length - 4);
                string actualHash = CalculateHash(body, salt);

                return string.Equals(actualHash, expectedHash, StringComparison.OrdinalIgnoreCase);
            }
            catch
            {
                return false;
            }
        }

        public static bool VerifySignature(Dictionary<string, string> parameters, string key, string checksum)
        {
            string paramString = GetStringByParams(parameters);
            return VerifySignature(paramString, key, checksum);
        }

        public static string CalculateHash(string input, string salt)
        {
            string combined = input + "|" + salt;
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(combined));
                StringBuilder sb = new StringBuilder();
                foreach (byte b in hashBytes)
                {
                    sb.Append(b.ToString("x2"));
                }
                return sb.ToString();
            }
        }

        private static string CalculateChecksum(string input, string key, string salt)
        {
            string hash = CalculateHash(input, salt);
            return Encrypt(hash + salt, key);
        }

        private static string GenerateRandomString(int length)
        {
            const string chars = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            byte[] randomBytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomBytes);
            }
            char[] result = new char[length];
            for (int i = 0; i < length; i++)
            {
                result[i] = chars[randomBytes[i] % chars.Length];
            }
            return new string(result);
        }

        public static string GetStringByParams(Dictionary<string, string> parameters)
        {
            if (parameters == null || parameters.Count == 0) return string.Empty;

            var sortedDict = new SortedDictionary<string, string>(parameters, StringComparer.Ordinal);
            var values = new List<string>();

            foreach (var kvp in sortedDict)
            {
                if (string.Equals(kvp.Key, "CHECKSUMHASH", StringComparison.OrdinalIgnoreCase)) continue;
                if (string.Equals(kvp.Key, "checksum", StringComparison.OrdinalIgnoreCase)) continue;
                if (kvp.Value == null) continue;

                string val = kvp.Value.Trim();
                if (val.Equals("null", StringComparison.OrdinalIgnoreCase)) continue;
                if (val.Contains("REFUND", StringComparison.OrdinalIgnoreCase)) continue;

                values.Add(val);
            }

            return string.Join("|", values);
        }
    }
}
