namespace GStockSW4.Models;

/// <summary>
/// Truck loading and return header combining [facturec] and [camion] fields.
/// </summary>
public sealed class TruckLoadingDocument
{
    public string NmrFc { get; set; } = string.Empty;
    public string Nmr_fc => NmrFc;
    public int Idf { get; set; }
    public string Ref { get; set; } = string.Empty;

    public DateTime DateFc { get; set; } = DateTime.Today;
    public DateTime Date_fc => DateFc;
    public DateTime? DateFr { get; set; }
    public DateTime? Date_fr => DateFr;

    public string Tim { get; set; } = string.Empty;
    public string Timr { get; set; } = string.Empty;

    public string Idca { get; set; } = string.Empty;
    public string Driver { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty;

    public decimal Mont { get; set; }
    public decimal Mon { get; set; }
    public decimal Monr { get; set; }
    public decimal Profi { get; set; }
    public decimal Vers { get; set; }
    public decimal Rest { get; set; }

    public string Etat { get; set; } = "En cours";
    public string Typ { get; set; } = "bon";
    public string Nom { get; set; } = string.Empty;
    public string NomR { get; set; } = string.Empty;
    public string NomE { get; set; } = string.Empty;
    public DateTime? DateE { get; set; }
    public string TimE { get; set; } = string.Empty;
    public int Nbr { get; set; }
}

/// <summary>
/// Loaded product line matching [charge].
/// </summary>
public sealed class TruckChargeLine
{
    public int Idch { get; set; }
    public string NmrFc { get; set; } = string.Empty;
    public string Nmr_fc => NmrFc;
    public int Nbrc { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Nompc { get; set; } = string.Empty;
    public decimal Pc { get; set; }
    public decimal Pa { get; set; }
    public double Qc { get; set; }
    public double Uc { get; set; }
    public double Mt { get; set; }
    public decimal Montc { get; set; }
    public decimal Profic { get; set; }
    public double Rms { get; set; }
    public DateTime Dat { get; set; } = DateTime.Today;
}

/// <summary>
/// Net sold line during truck route matching [tvent].
/// </summary>
public sealed class TruckSoldLine
{
    public int Idtv { get; set; }
    public string NmrFc { get; set; } = string.Empty;
    public int Nbrt { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Nompt { get; set; } = string.Empty;
    public decimal Pt { get; set; }
    public decimal Pa { get; set; }
    public double Qt { get; set; }
    public int Ut { get; set; }
    public int Mt { get; set; }
    public decimal Montt { get; set; }
    public decimal Profit { get; set; }
    public DateTime Dat { get; set; } = DateTime.Today;
}

/// <summary>
/// Returned unsold line matching [retour].
/// </summary>
public sealed class TruckReturnLine
{
    public int Idre { get; set; }
    public string NmrFc { get; set; } = string.Empty;
    public int Nbrr { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Nompr { get; set; } = string.Empty;
    public decimal Pr { get; set; }
    public decimal Pa { get; set; }
    public double Qr { get; set; }
    public double Ur { get; set; }
    public double Mt { get; set; }
    public decimal Montr { get; set; }
    public decimal Profir { get; set; }
    public DateTime Dat { get; set; } = DateTime.Today;
}

/// <summary>
/// Route expenses & commission matching [camser].
/// </summary>
public sealed class TruckExpense
{
    public int Id { get; set; }
    public string Idca { get; set; } = string.Empty;
    public string NmrFc { get; set; } = string.Empty;
    public DateTime Dat { get; set; } = DateTime.Today;
    public decimal Gaz { get; set; }
    public decimal Pane { get; set; }
    public decimal Piece { get; set; }
    public decimal Repas { get; set; }
    public decimal Divers { get; set; }
    public decimal Remise { get; set; }
    public string Tex { get; set; } = string.Empty;

    public decimal TotalFrais => Gaz + Pane + Piece + Repas + Divers + Remise;
}
