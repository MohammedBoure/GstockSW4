using System.IO;
using System.Text;
using System.Text.Json;
using GStockSW4.Models;

namespace GStockSW4.Services;

/// <summary>
/// Granular module and sensitivity permissions stored per username and enforced across the shell, POS, and document editors.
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
}

public static class UserPermissionsService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static string StoreFilePath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
        "GStockSW4",
        "permissions.json");

    public static event EventHandler? PermissionsChanged;

    public static UserPermissionSet Current => GetPermissions(SessionService.Instance.CurrentUser);

    public static UserPermissionSet GetPermissions(Account? user)
    {
        if (user == null) return new UserPermissionSet();
        if (user.IsAdmin) return new UserPermissionSet();

        var all = LoadAll();
        if (all.TryGetValue(user.Nom.Trim(), out var saved))
            return saved;

        return UserPermissionSet.DefaultForRole(user.Typ);
    }

    public static void SavePermissions(string username, UserPermissionSet perms)
    {
        if (string.IsNullOrWhiteSpace(username)) return;
        var all = LoadAll();
        all[username.Trim()] = perms;
        Directory.CreateDirectory(Path.GetDirectoryName(StoreFilePath)!);
        File.WriteAllText(StoreFilePath, JsonSerializer.Serialize(all, JsonOptions), Encoding.UTF8);
        PermissionsChanged?.Invoke(null, EventArgs.Empty);
    }

    private static Dictionary<string, UserPermissionSet> LoadAll()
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
}
