using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using CyberVault.Models;

namespace CyberVault.Services
{
    public static class VaultService
    {
        private const string VaultFile =
            "Data/vault.dat";

        public static List<PasswordEntry>
            LoadEntries()
        {
            if (!File.Exists(VaultFile))
                return new();

            string encrypted =
                File.ReadAllText(VaultFile);

            string json =
                EncryptionService.Decrypt(
                    encrypted);

            return JsonSerializer.Deserialize<
                   List<PasswordEntry>>(json)
                   ?? new();
        }

        public static void SaveEntries(
            List<PasswordEntry> entries)
        {
            Directory.CreateDirectory("Data");

            string json =
                JsonSerializer.Serialize(
                    entries,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

            string encrypted =
                EncryptionService.Encrypt(
                    json);

            File.WriteAllText(
                VaultFile,
                encrypted);
        }
    }
}