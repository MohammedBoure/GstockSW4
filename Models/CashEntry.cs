namespace GStockSW4.Models;

/// <summary>
/// Cash register entry matching SQL Server table [caisse].
/// Positive [Mon] represents an inflow ("Entrée"); negative [Mon] represents an outflow ("Sortie").
/// </summary>
public sealed class CashEntry
{
    public int Id { get; set; }
    public string Nm { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public decimal Mon { get; set; }
    public DateTime Dat { get; set; } = DateTime.Today;
    public string Tex { get; set; } = string.Empty;
    public string Ref { get; set; } = string.Empty;
    public string RefC { get; set; } = string.Empty;
    public string Tim { get; set; } = string.Empty;
    public string NmrF { get; set; } = string.Empty;
    public string NmrR { get; set; } = string.Empty;
    public string NmrFc { get; set; } = string.Empty;
    public string NmrC { get; set; } = string.Empty;
    public short Ncaisse { get; set; } = 1;
}
