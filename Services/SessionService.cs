using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Services;

/// <summary>
/// Centralized application session state (database connection, active user, company info, and settings).
/// </summary>
public sealed class SessionService
{
    private readonly CompanyRepository _companyRepo = new();
    private readonly SettingsRepository _settingsRepo = new();
    private readonly LogRepository _logRepo = new();

    public static SessionService Instance { get; } = new();

    public Account? CurrentUser { get; private set; }
    public CompanyInfo? Company { get; private set; }
    public AppSettings? Settings { get; private set; }
    public string ServerName { get; private set; } = DatabaseSettings.GetSavedServerName();
    public bool IsConnected { get; private set; }
    public string ConnectionError { get; private set; } = string.Empty;

    public bool IsAuthenticated => CurrentUser != null;
    public bool IsAdmin => CurrentUser?.IsAdmin == true;

    public event EventHandler? SessionChanged;

    public async Task<bool> InitializeAsync(string? serverOverride = null)
    {
        if (!string.IsNullOrWhiteSpace(serverOverride))
            ServerName = serverOverride.Trim();
        else
            ServerName = DatabaseSettings.GetSavedServerName();

        var (ok, msg) = await SqlConnectionFactory.TestConnectionAsync(serverOverride);
        IsConnected = ok;
        ConnectionError = ok ? string.Empty : msg;

        if (ok)
        {
            if (!string.IsNullOrWhiteSpace(serverOverride))
                DatabaseSettings.SaveServerName(ServerName);

            await ReloadCompanyAsync();
            await ReloadSettingsAsync();
        }

        SessionChanged?.Invoke(this, EventArgs.Empty);
        return ok;
    }

    public async Task SignInAsync(Account user)
    {
        CurrentUser = user;
        IsConnected = true;
        ConnectionError = string.Empty;

        await ReloadCompanyAsync();
        await ReloadSettingsAsync();
        await SafeWriteLogAsync(user.Nom, $"Connexion : {user.Nom}", "AUTH");

        SessionChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task SignOutAsync()
    {
        if (CurrentUser != null)
        {
            await SafeWriteLogAsync(CurrentUser.Nom, $"Déconnexion : {CurrentUser.Nom}", "AUTH");
            CurrentUser = null;
        }
        SessionChanged?.Invoke(this, EventArgs.Empty);
    }

    public async Task ReloadCompanyAsync()
    {
        if (!IsConnected) return;
        Company = await _companyRepo.GetCompanyAsync();
    }

    public async Task ReloadSettingsAsync()
    {
        if (!IsConnected) return;
        Settings = await _settingsRepo.GetSettingsAsync();
    }

    private async Task SafeWriteLogAsync(string user, string operation, string type)
    {
        try
        {
            await _logRepo.WriteLogAsync(user, operation, type);
        }
        catch
        {
            // Logging must not block authentication state changes
        }
    }
}
