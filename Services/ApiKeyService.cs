using System;
using System.IO;
using System.Security.Cryptography;
using System.Text.Json;
using CokluYapayZekaFikirKarsilastirma.Models;

namespace CokluYapayZekaFikirKarsilastirma.Services
{
    public static class ApiKeyService
    {
        private static readonly string folderPath = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "CokluYapayZekaFikirKarsilastirma");

        private static readonly string filePath =
            Path.Combine(folderPath, "apisettings.dat");

        public static void Save(ApiSettings settings)
        {
            Directory.CreateDirectory(folderPath);

            byte[] data =
                JsonSerializer.SerializeToUtf8Bytes(settings);

            byte[] encryptedData = ProtectedData.Protect(
                data,
                null,
                DataProtectionScope.CurrentUser);

            File.WriteAllBytes(filePath, encryptedData);
        }

        public static ApiSettings Load()
        {
            if (!File.Exists(filePath))
                return new ApiSettings();

            byte[] encryptedData = File.ReadAllBytes(filePath);

            byte[] data = ProtectedData.Unprotect(
                encryptedData,
                null,
                DataProtectionScope.CurrentUser);

            return JsonSerializer.Deserialize<ApiSettings>(data)
                   ?? new ApiSettings();
        }
    }
}