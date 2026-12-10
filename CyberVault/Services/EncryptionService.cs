using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CyberVault.Services
{
    public static class EncryptionService
    {
        private const string Key = "CyberVaultMasterKey123";

        public static string Encrypt(string text)
        {
            using Aes aes = Aes.Create();

            aes.Key = SHA256.HashData(
                Encoding.UTF8.GetBytes(Key));

            aes.GenerateIV();

            using MemoryStream ms = new();

            ms.Write(aes.IV, 0, aes.IV.Length);

            using CryptoStream cs = new(
                ms,
                aes.CreateEncryptor(),
                CryptoStreamMode.Write);

            byte[] bytes =
                Encoding.UTF8.GetBytes(text);

            cs.Write(bytes, 0, bytes.Length);

            cs.Close();

            return Convert.ToBase64String(
                ms.ToArray());
        }

        public static string Decrypt(string encrypted)
        {
            byte[] fullCipher =
                Convert.FromBase64String(encrypted);

            using Aes aes = Aes.Create();

            aes.Key = SHA256.HashData(
                Encoding.UTF8.GetBytes(Key));

            byte[] iv = new byte[16];

            Array.Copy(
                fullCipher,
                iv,
                iv.Length);

            aes.IV = iv;

            using MemoryStream ms =
                new(
                    fullCipher,
                    16,
                    fullCipher.Length - 16);

            using CryptoStream cs =
                new(
                    ms,
                    aes.CreateDecryptor(),
                    CryptoStreamMode.Read);

            using StreamReader sr =
                new(cs);

            return sr.ReadToEnd();
        }
    }
}