using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace CyberVault.Services
{
    public static class MasterPasswordService
    {
        private const string HashFile = "Data/master.hash";

        public static bool MasterPasswordExists()
        {
            return File.Exists(HashFile)
                   && !string.IsNullOrWhiteSpace(
                       File.ReadAllText(HashFile));
        }

        public static void SavePassword(string password)
        {
            string hash = HashPassword(password);

            File.WriteAllText(HashFile, hash);
        }

        public static bool VerifyPassword(string password)
        {
            if (!File.Exists(HashFile))
                return false;

            string savedHash =
                File.ReadAllText(HashFile);

            string enteredHash =
                HashPassword(password);

            return savedHash == enteredHash;
        }

        private static string HashPassword(string password)
        {
            byte[] data =
                SHA256.HashData(
                    Encoding.UTF8.GetBytes(password));

            return Convert.ToBase64String(data);
        }
    }
}