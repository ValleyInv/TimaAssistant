namespace TimaAssistant
{
    public class FtpProvisioningService
    {
        public const string DefaultEndpoint = "https://audits.valleycount.com/api/v1/ftp-provision";

        /// <summary>
        /// Simulates fetching FTP credentials & configuration from audits.valleycount.com using an API token.
        /// </summary>
        public async Task<(bool Success, FtpConfig? Config, string Message)> FetchFtpConfigAsync(string token, string endpoint = DefaultEndpoint)
        {
            if (string.IsNullOrWhiteSpace(token))
            {
                return (false, null, "API Token is required.");
            }

            // Simulate network latency for API call to audits.valleycount.com
            await Task.Delay(1200);

            // Mock validation rule for fake API call
            if (token.Trim().Length < 5)
            {
                return (false, null, "Invalid API token. Token must be at least 5 characters.");
            }

            // Return mock FTP configuration retrieved from audits.valleycount.com
            var config = new FtpConfig
            {
                Host = "audits.valleycount.com",
                Port = 21,
                Username = "titan_archive_uploader",
                Password = $"vct_{Guid.NewGuid().ToString("N")[..12]}", // Dynamic secure mock password
                RemotePath = "/ArchivedInventories/TPKJ_Vault/",
                UsePassive = true,
                IsConfigured = true,
                FetchedAt = DateTime.Now
            };

            // Encrypt and persist locally via DPAPI
            config.SaveEncrypted();

            return (true, config, $"Successfully retrieved FTP configuration from {endpoint}!");
        }
    }
}
