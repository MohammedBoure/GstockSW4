using System.IO;

namespace GStockSW4.Services;

/// <summary>
/// SQL Server connection configuration supporting environment override and persisted server name.
/// </summary>
public static class DatabaseSettings
{
    public const string DefaultServerName = @".\SQLEXPRESS";

    public const string DefaultConnectionString =
        @"Server=.\SQLEXPRESS;Database=gstock;Integrated Security=True;TrustServerCertificate=True;";

    private static string ServerConfigFile => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "GStockSW4",
        "server.cfg");

    public static string BuildConnectionString(string serverName)
    {
        var clean = string.IsNullOrWhiteSpace(serverName) ? DefaultServerName : serverName.Trim();
        return $"Server={clean};Database=gstock;Integrated Security=True;TrustServerCertificate=True;";
    }

    public static string GetSavedServerName()
    {
        try
        {
            if (File.Exists(ServerConfigFile))
            {
                var content = File.ReadAllText(ServerConfigFile).Trim();
                if (!string.IsNullOrWhiteSpace(content))
                    return content;
            }
        }
        catch
        {
            // Fall back to default server name
        }
        return DefaultServerName;
    }

    public static void SaveServerName(string serverName)
    {
        var clean = string.IsNullOrWhiteSpace(serverName) ? DefaultServerName : serverName.Trim();
        var dir = Path.GetDirectoryName(ServerConfigFile);
        if (!string.IsNullOrWhiteSpace(dir))
            Directory.CreateDirectory(dir);
        File.WriteAllText(ServerConfigFile, clean);
    }

    public static string GetConnectionString(string? serverOverride = null)
    {
        if (!string.IsNullOrWhiteSpace(serverOverride))
            return BuildConnectionString(serverOverride);

        var env = Environment.GetEnvironmentVariable("GSTOCK_CONNECTION_STRING");
        if (!string.IsNullOrWhiteSpace(env))
            return env;

        return BuildConnectionString(GetSavedServerName());
    }
}
