namespace GStockSW4.Models;

/// <summary>
/// Damaged/defective ("Casse") or promotional ("Promo") stock adjustment entry matching [procas].
/// </summary>
public sealed class PromoCasseEntry
{
    public int Idpc { get; set; }
    public string Typ { get; set; } = "Casse";
    public string Idref { get; set; } = string.Empty;
    public string Nomp { get; set; } = string.Empty;
    public DateTime DatePc { get; set; } = DateTime.Today;
    public DateTime Date_pc => DatePc;
    public decimal Ppc { get; set; }
    public decimal Pa { get; set; }
    public int Qpc { get; set; }
    public int Upc { get; set; }
    public double Mtpc { get; set; }
    public decimal Mont { get; set; }
    public decimal Los { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Tim { get; set; } = string.Empty;
}
