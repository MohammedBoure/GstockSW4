namespace GStockSW4.Models;

/// <summary>
/// Purchase/modification price history entry joining [prodhis], [recu], and [fournisseur] (matches [VPHis]).
/// </summary>
public sealed class ProductPriceHistoryItem
{
    public string NmrR { get; set; } = string.Empty;
    public string Nmr_r => NmrR;
    public string Raison { get; set; } = string.Empty;
    public DateTime DateR { get; set; }
    public DateTime Date_r => DateR;
    public string Tim { get; set; } = string.Empty;
    public double Qtr { get; set; }
    public decimal Oldp { get; set; }
    public double Qtt { get; set; }
    public decimal Newp { get; set; }
    public string Idref { get; set; } = string.Empty;
}

/// <summary>
/// Product creation & modification audit record matching [hisprod].
/// </summary>
public sealed class ProductAuditHistoryItem
{
    public string Idref { get; set; } = string.Empty;
    public string Nomin { get; set; } = string.Empty;
    public DateTime? Dayin { get; set; }
    public string Timin { get; set; } = string.Empty;
    public string NomE { get; set; } = string.Empty;
    public string Nom_e => NomE;
    public DateTime? DayE { get; set; }
    public DateTime? Day_e => DayE;
    public string TimE { get; set; } = string.Empty;
    public string Tim_e => TimE;
}
