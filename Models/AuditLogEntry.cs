namespace GStockSW4.Models;

/// <summary>
/// Audit trail entry matching SQL Server table [log].
/// </summary>
public sealed class AuditLogEntry
{
    public int Idd { get; set; }
    public string Userr { get; set; } = string.Empty;
    public string Op { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public string Ref { get; set; } = string.Empty;
    public string Client { get; set; } = string.Empty;
    public DateTime? Dat { get; set; }
    public string Tim { get; set; } = string.Empty;
}
