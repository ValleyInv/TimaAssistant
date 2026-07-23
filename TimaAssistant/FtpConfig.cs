using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace TimaAssistant
{
    public class FtpConfig
    {
        public string Host { get; set; } = "ftp.valleycount.com";
        public int Port { get; set; } = 21;
        public string Username { get; set; } = "titan_audit_user";
        public string Password { get; set; } = "SuperSecretPassword123!";
        public string RemotePath { get; set; } = "/ArchivedInventories/";
        public bool UsePassive { get; set; } = true;
        public bool IsConfigured { get; set; } = false;
        public DateTime FetchedAt { get; set; } = DateTime.Now;

        private static readonly string StoragePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "TIMAAssistant",
            "ftp_config.dat"
        );

        public void SaveEncrypted()
        {
            try
            {
                string json = JsonSerializer.Serialize(this);
                byte[] rawData = Encoding.UTF8.GetBytes(json);

                byte[] encryptedData;
                if (OperatingSystem.IsWindows())
                {
                    encryptedData = ProtectedData.Protect(rawData, null, DataProtectionScope.CurrentUser);
                }
                else
                {
                    encryptedData = rawData;
                }

                string dir = Path.GetDirectoryName(StoragePath)!;
                if (!Directory.Exists(dir))
                {
                    Directory.CreateDirectory(dir);
                }

                File.WriteAllBytes(StoragePath, encryptedData);
            }
            catch
            {
                // Fallback or ignore save failure if permissions restricted
            }
        }

        public static FtpConfig LoadEncrypted()
        {
            try
            {
                if (!File.Exists(StoragePath))
                {
                    return new FtpConfig();
                }

                byte[] encryptedData = File.ReadAllBytes(StoragePath);
                byte[] rawData;

                if (OperatingSystem.IsWindows())
                {
                    rawData = ProtectedData.Unprotect(encryptedData, null, DataProtectionScope.CurrentUser);
                }
                else
                {
                    rawData = encryptedData;
                }

                string json = Encoding.UTF8.GetString(rawData);
                var config = JsonSerializer.Deserialize<FtpConfig>(json);
                return config ?? new FtpConfig();
            }
            catch
            {
                return new FtpConfig();
            }
        }
    }
}
