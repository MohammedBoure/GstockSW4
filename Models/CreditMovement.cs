namespace GStockSW4.Models;

/// <summary>
/// Shared ledger movement record for [credit], [fcredit], and [ccredit].
/// </summary>
public sealed class CreditMovement
{
    public int Idcr { get; set; }
    public string EntityCode { get; set; } = string.Empty;
    public decimal Mon { get; set; }
    public decimal Res { get; set; }
    public decimal Ver { get; set; }
    public DateTime? Dat { get; set; }
    public string Tim { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public string Tex { get; set; } = string.Empty;
    public string Ref { get; set; } = string.Empty;
    public string Paie { get; set; } = string.Empty;
    public decimal Ecart { get; set; }
}

/// <summary>
/// Aggregated balance totals (Montant, Versé, Crédit) for a Client, Supplier, or Truck.
/// </summary>
public sealed class BalanceSummary
{
    public decimal Montant { get; set; }
    public decimal ManualCredit { get; set; }
    public decimal Verse { get; set; }
    public decimal Credit => Montant + ManualCredit - Verse;
}
