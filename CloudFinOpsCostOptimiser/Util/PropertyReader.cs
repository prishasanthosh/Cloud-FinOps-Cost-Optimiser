using System.Text.Json;

namespace CloudFinOpsCostOptimiser.Util
{
    public static class PropertyReader
    {
        private const string DefaultSettingsFile = "appsettings.json";

        public static string GetConnectionString(string? settingsFilePath = null)
        {
            string filePath = settingsFilePath ?? Path.Combine(AppContext.BaseDirectory, DefaultSettingsFile);
            if (!File.Exists(filePath))
            {
                filePath = DefaultSettingsFile;
            }

            if (!File.Exists(filePath))
            {
                throw new FileNotFoundException($"Database configuration file '{filePath}' was not found.");
            }

            string json = File.ReadAllText(filePath);
            using JsonDocument doc = JsonDocument.Parse(json);

            if (!doc.RootElement.TryGetProperty("DatabaseSettings", out JsonElement dbSection))
            {
                throw new InvalidOperationException("Missing 'DatabaseSettings' section in appsettings.json.");
            }

            string server = dbSection.GetProperty("Server").GetString() ?? "localhost";
            int port = dbSection.TryGetProperty("Port", out JsonElement portProp) ? portProp.GetInt32() : 1433;
            string database = dbSection.GetProperty("Database").GetString() ?? "CloudFinOpsDb";
            bool integratedSecurity = dbSection.TryGetProperty("IntegratedSecurity", out JsonElement intSecProp) && intSecProp.GetBoolean();
            bool trustCert = !dbSection.TryGetProperty("TrustServerCertificate", out JsonElement trustProp) || trustProp.GetBoolean();

            string dataSource = port == 1433 ? server : $"{server},{port}";

            if (integratedSecurity)
            {
                return $"Server={dataSource};Database={database};Integrated Security=True;TrustServerCertificate={trustCert};";
            }

            string userId = dbSection.GetProperty("UserId").GetString() ?? string.Empty;
            string password = dbSection.GetProperty("Password").GetString() ?? string.Empty;

            return $"Server={dataSource};Database={database};User Id={userId};Password={password};TrustServerCertificate={trustCert};";
        }
    }
}