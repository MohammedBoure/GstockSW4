namespace GStockSW4.Setup.Models;

public enum SetupInstallMode
{
    Server = 0,
    Client = 1,
    UpdateRepair = 2,
    ReconfigureNetwork = 3,
    Uninstall = 4
}

public sealed class LocalSqlInstanceInfo
{
    public string InstanceName { get; set; } = string.Empty;
    public string ServiceName { get; set; } = string.Empty;
    public string ConnectionTarget { get; set; } = string.Empty;
    public bool IsRunning { get; set; }

    public override string ToString() =>
        $"{ConnectionTarget} ({(IsRunning ? "En cours" : "Arrêté")})";
}

public sealed class ExistingInstallationInfo
{
    public bool IsInstalled { get; set; }
    public string InstallPath { get; set; } = string.Empty;
    public string InstalledVersion { get; set; } = string.Empty;
    public string CurrentRole { get; set; } = "Server";
    public string CurrentServer { get; set; } = @".\SQLEXPRESS";
    public bool CurrentUseSqlAuth { get; set; }
    public string CurrentSqlUser { get; set; } = string.Empty;
}

public sealed class DiscoveredLanServer
{
    public string HostName { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
    public string SqlInstance { get; set; } = "SQLEXPRESS";
    public int SqlPort { get; set; } = 1433;
    public string DatabaseName { get; set; } = "gstock";
    public string AuthHint { get; set; } = "Sql";
    public string SqlUserHint { get; set; } = string.Empty;
    public string Source { get; set; } = "GStock Beacon";

    public string SuggestedServerAddress
    {
        get
        {
            var host = !string.IsNullOrWhiteSpace(IpAddress) ? IpAddress : HostName;
            if (SqlPort > 0)
                return $"{host},{SqlPort}";
            return string.IsNullOrWhiteSpace(SqlInstance) ? host : $@"{host}\{SqlInstance}";
        }
    }
}

public sealed class InstallOptions
{
    public SetupInstallMode Mode { get; set; } = SetupInstallMode.Server;
    public string InstallDir { get; set; } = string.Empty;
    public string ServerAddress { get; set; } = @".\SQLEXPRESS";
    public string DatabaseName { get; set; } = "gstock";
    public bool UseSqlAuth { get; set; }
    public string SqlUser { get; set; } = string.Empty;
    public string SqlPassword { get; set; } = string.Empty;
    public bool InitializeDatabaseIfMissing { get; set; } = true;
    public bool ConfigureLanFirewallAndSql { get; set; } = true;
    public bool CreateDesktopShortcut { get; set; } = true;
    public bool CreateStartMenuShortcut { get; set; } = true;
    public bool LaunchAfterInstall { get; set; } = true;
    public bool PurgeAllAppDataAndConfig { get; set; } = true;
    public bool DeleteDatabaseOnUninstall { get; set; } = false;
}
