namespace GStockSW4.Models;

/// <summary>
/// POS receipt header matching [bon] / [bon2] / [bon3].
/// </summary>
public sealed class PosDocument
{
    public string NmrF { get; set; } = string.Empty;
    public int Idf { get; set; }
    public string Ref { get; set; } = string.Empty;
    public DateTime DateF { get; set; } = DateTime.Today;
    public string Tim { get; set; } = string.Empty;
    public string Nclient { get; set; } = "0001";
    public string Raison { get; set; } = "CLIENTCOMPTOIR";
    public decimal Mont { get; set; }
    public decimal Profi { get; set; }
    public decimal Rms { get; set; }
    public decimal Rems { get; set; }
    public decimal Vers { get; set; }
    public decimal Rest { get; set; }
    public string Etat { get; set; } = "Payé";
    public string Nom { get; set; } = string.Empty;
    public string Tablnbr { get; set; } = string.Empty;
    public int Nbr { get; set; }
}

/// <summary>
/// POS receipt line matching [comptoir] / [comptoir2] / [comptoir3].
/// </summary>
public sealed class PosLine
{
    public int Idc { get; set; }
    public string NmrF { get; set; } = string.Empty;
    public int Nbr { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Nomp { get; set; } = string.Empty;
    public string Cb { get; set; } = string.Empty;
    public decimal Pv { get; set; }
    public decimal Pa { get; set; }
    public double Qv { get; set; }
    public double Uv { get; set; }
    public double Mt { get; set; }
    public decimal Mont { get; set; }
    public decimal Profi { get; set; }
    public double Rms { get; set; }
    public double Rmsp => Rms;
    public double Qt { get; set; }
    public double U { get; set; }
    public double Alert { get; set; }
    public string Rev { get; set; } = string.Empty;
    public DateTime? Datexp { get; set; }
    public string Exp { get; set; } = "0";
    public DateTime Dat { get; set; } = DateTime.Today;
}

/// <summary>
/// Held POS/order ticket in [attent].
/// </summary>
public sealed class PendingSlip
{
    public int Id { get; set; }
    public string NmrF { get; set; } = string.Empty;
    public string NmrB { get; set; } = string.Empty;
    public string NmrB2 { get; set; } = string.Empty;
    public string NmrB3 { get; set; } = string.Empty;
    public string Poste { get; set; } = string.Empty;
    public string Occup { get; set; } = string.Empty;
    public string Nclient { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
}

/// <summary>
/// POS quick-access favorite button mapping in [TFav].
/// </summary>
public sealed class PosFavorite
{
    public int Id { get; set; }
    public string Nom { get; set; } = string.Empty;
    public string Btn { get; set; } = string.Empty;
}
