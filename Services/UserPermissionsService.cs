using System.IO;
using System.Text;
using System.Text.Json;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Services;

/// <summary>
/// Granular module and sensitivity permissions stored centrally in SQL Server ([dbo].[user_permissions])
/// so changes made on the Server PC immediately sync across all LAN POS terminals.
/// Falls back to a local JSON mirror only when offline.
/// </summary>
public sealed class UserPermissionSet
{
    public bool Clients { get; set; } = true;
    public bool Fournisseurs { get; set; } = true;
    public bool Factures { get; set; } = true;
    public bool Bons { get; set; } = true;
    public bool Proforma { get; set; } = true;
    public bool Produits { get; set; } = true;
    public bool Avoire { get; set; } = true;
    public bool Comptoir { get; set; } = true;
    public bool GestionCamion { get; set; } = true;
    public bool Casse { get; set; } = true;
    public bool AllowDeleteDocuments { get; set; } = true;
    public bool AllowViewProfitAndPurchaseCost { get; set; } = true;

    public static UserPermissionSet DefaultForRole(string? role)
    {
        if (string.Equals(role?.Trim(), "ADMIN", StringComparison.OrdinalIgnoreCase))
            return new UserPermissionSet();

        return new UserPermissionSet
        {
            Clients = true,
            Fournisseurs = false,
            Factures = false,
            Bons = true,
            Proforma = false,
            Produits = true,
            Avoire = false,
            Comptoir = true,
            GestionCamion = false,
            Casse = false,
            AllowDeleteDocuments = false,
            AllowViewProfitAndPurchaseCost = false
        };
    }

    public bool ValueEquals(UserPermissionSet? other)
    {
        if (other == null) return false;
        return Clients == other.Clients &&
               Fournisseurs == other.Fournisseurs &&
               Factures == other.Factures &&
               Bons == other.Bons &&
               Proforma == other.Proforma &&
               Produits == other.Produits &&
               Avoire == other.Avoire &&
               Comptoir == other.Comptoir &&
               GestionCamion == other.GestionCamion &&
               Casse == other.Casse &&
               AllowDeleteDocuments == other.AllowDeleteDocuments &&
               AllowViewProfitAndPurchaseCost == other.AllowViewProfitAndPurchaseCost;
    }
}

public static class UserPermissionsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    private static readonly UserPermissionsRepository Repo = new();
    private static readonly object CacheLock = new();
    private static Dictionary<string, UserPermissionSet> _cache = new(StringComparer.OrdinalIgnoreCase);
    private static DateTime _lastLoadedUtc = DateTime.MinValue;
    private static readonly TimeSpan CacheTtl = TimeSpan.FromSeconds(15);

    public static string StoreFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "GStockSW4",
        "permissions.json");

    public static event EventHandler? PermissionsChanged;

    public static UserPermissionSet Current => GetPermissions(SessionService.Instance.CurrentUser);

    public static void ClearCache()
    {
        lock (CacheLock)
        {
            _cache.Clear();
            _lastLoadedUtc = DateTime.MinValue;
        }
    }

    /// <summary>
    /// Reloads all user permissions from SQL Server and migrates any legacy local JSON entries not yet in SQL.
    /// </summary>
    public static async Task ReloadAsync(bool notifyIfCurrentChanged = true)
    {
        try
        {
            var beforeCurrent = GetCachedForCurrent();
            var sqlDict = await Repo.GetAllAsync();

            // One-time seamless migration of legacy local permissions.json into SQL Server
            var localDict = LoadLocalMirror();
            foreach (var (user, perms) in localDict)
            {
                if (!sqlDict.ContainsKey(user))
                {
                    await Repo.SaveAsync(user, perms, "MIGRATION");
                    sqlDict[user] = perms;
                }
            }

            lock (CacheLock)
            {
                _cache = sqlDict;
                _lastLoadedUtc = DateTime.UtcNow;
            }

            SaveLocalMirror(sqlDict);

            if (notifyIfCurrentChanged)
            {
                var afterCurrent = GetCachedForCurrent();
                if (!beforeCurrent.ValueEquals(afterCurrent))
                    PermissionsChanged?.Invoke(null, EventArgs.Empty);
            }
        }
        catch
        {
            // Offline fallback: retain existing cache or read local mirror
            lock (CacheLock)
            {
                if (_cache.Count == 0)
                    _cache = LoadLocalMirror();
            }
        }
    }

    public static UserPermissionSet GetPermissions(Account? user)
    {
        if (user == null) return new UserPermissionSet();
        if (user.IsAdmin) return new UserPermissionSet();

        Dictionary<string, UserPermissionSet> snapshot;
        bool isStale;
        lock (CacheLock)
        {
            if (_cache.Count == 0)
                _cache = LoadLocalMirror();
            snapshot = _cache;
            isStale = (DateTime.UtcNow - _lastLoadedUtc) > CacheTtl;
        }

        if (isStale && SessionService.Instance.IsConnected)
        {
            _ = Task.Run(() => ReloadAsync(notifyIfCurrentChanged: true));
        }

        if (snapshot.TryGetValue(user.Nom.Trim(), out var saved))
            return saved;

        return UserPermissionSet.DefaultForRole(user.Typ);
    }

    public static async Task SavePermissionsAsync(string username, UserPermissionSet perms, string? updatedBy = null)
    {
        if (string.IsNullOrWhiteSpace(username)) return;
        var userKey = username.Trim();
        var actor = string.IsNullOrWhiteSpace(updatedBy)
            ? (SessionService.Instance.CurrentUser?.Nom ?? "ADMIN")
            : updatedBy;

        await Repo.SaveAsync(userKey, perms, actor);

        Dictionary<string, UserPermissionSet> copy;
        lock (CacheLock)
        {
            _cache[userKey] = perms;
            _lastLoadedUtc = DateTime.UtcNow;
            copy = new Dictionary<string, UserPermissionSet>(_cache, StringComparer.OrdinalIgnoreCase);
        }

        SaveLocalMirror(copy);
        PermissionsChanged?.Invoke(null, EventArgs.Empty);
    }

    public static void SavePermissions(string username, UserPermissionSet perms)
    {
        SavePermissionsAsync(username, perms).GetAwaiter().GetResult();
    }

    private static UserPermissionSet GetCachedForCurrent()
    {
        var user = SessionService.Instance.CurrentUser;
        if (user == null || user.IsAdmin) return new UserPermissionSet();
        lock (CacheLock)
        {
            if (_cache.TryGetValue(user.Nom.Trim(), out var saved))
                return saved;
        }
        return UserPermissionSet.DefaultForRole(user.Typ);
    }

    private static Dictionary<string, UserPermissionSet> LoadLocalMirror()
    {
        try
        {
            if (File.Exists(StoreFilePath))
            {
                var json = File.ReadAllText(StoreFilePath, Encoding.UTF8);
                if (!string.IsNullOrWhiteSpace(json))
                {
                    var dict = JsonSerializer.Deserialize<Dictionary<string, UserPermissionSet>>(json, JsonOptions);
                    if (dict != null)
                        return new Dictionary<string, UserPermissionSet>(dict, StringComparer.OrdinalIgnoreCase);
                }
            }
        }
        catch { }
        return new Dictionary<string, UserPermissionSet>(StringComparer.OrdinalIgnoreCase);
    }

    private static void SaveLocalMirror(Dictionary<string, UserPermissionSet> dict)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(StoreFilePath)!);
            File.WriteAllText(StoreFilePath, JsonSerializer.Serialize(dict, JsonOptions), Encoding.UTF8);
        }
        catch { }
    }
}
