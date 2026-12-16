namespace GStockSW4.Models;

/// <summary>
/// Product catalog record matching SQL Server table [product].
/// </summary>
public sealed class Product
{
    public double Idp { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Desi { get; set; } = string.Empty;
    public string Desiar { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public string Mar { get; set; } = string.Empty;
    public string Fam2 { get; set; } = string.Empty;
    public string Grou { get; set; } = string.Empty;

    public decimal Pa { get; set; }
    public decimal Pu { get; set; }
    public decimal Pch { get; set; }
    public decimal Ps { get; set; }
    public decimal Ptv { get; set; }

    public double Qt { get; set; }
    public double U { get; set; }
    public short Qu { get; set; } = 1;

    public string Barcod { get; set; } = string.Empty;
    public string Refa { get; set; } = string.Empty;
    public double Alert { get; set; } = 1;
    public string Alertyn { get; set; } = "N";
    public string Mesu { get; set; } = "Pcs";
    public double Mc { get; set; }
    public string Disp { get; set; } = "1";
    public string Minus { get; set; } = "0";
    public string Destocker { get; set; } = "1";
    public string Exp { get; set; } = "0";
    public DateTime? Datexp { get; set; }
    public string Pat { get; set; } = "pdct.png";
    public string Rev { get; set; } = string.Empty;
    public short Num { get; set; }

    public decimal Unc => (decimal)Qt * Math.Max(1, (int)Qu) + (decimal)U;
    public decimal UNC => Unc;
}
