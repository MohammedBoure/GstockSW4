namespace GStockSW4.Models;

/// <summary>
/// User account record matching SQL Server table [account].
/// </summary>
public sealed class Account
{
    public int ID { get; set; }
    public string Typ { get; set; } = "USER";
    public string Nom { get; set; } = string.Empty;
    public string Mdp { get; set; } = string.Empty;
    public string Del { get; set; } = "1";

    public bool IsAdmin => string.Equals(Typ?.Trim(), "ADMIN", StringComparison.OrdinalIgnoreCase);
    public bool IsDeletable => !string.Equals(Del?.Trim(), "0", StringComparison.Ordinal);
}
