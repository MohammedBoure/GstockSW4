namespace GStockSW4.Models;

/// <summary>
/// Sales document header combining [facture], [cal], and [client] fields.
/// </summary>
public sealed class SaleDocument
{
    public string NmrF { get; set; } = string.Empty;
    public int Idf { get; set; }
    public string Ref { get; set; } = string.Empty;
    public DateTime DateF { get; set; } = DateTime.Today;
    public DateTime Date_f => DateF;
    public string Tim { get; set; } = string.Empty;

    public string Nclient { get; set; } = "0001";
    public string Raison { get; set; } = string.Empty;
    public string Typ { get; set; } = "bon"; // "bon", "Facture", "Proforma", "Avoire"
    public string Typ2 { get; set; } = "Détail";
    public string Etat { get; set; } = "Payé"; // "Payé", "Crédit", "Avance"
    public string Paie { get; set; } = "Espèce";
    public string Liv { get; set; } = string.Empty;
    public string Tex { get; set; } = string.Empty;

    public decimal Mont { get; set; }   // Montant HT
    public decimal Profi { get; set; }  // Profit
    public double Tvan { get; set; }    // TVA %
    public decimal Tva { get; set; }    // TVA amount
    public double Remise { get; set; }  // Remise %
    public decimal Rms { get; set; }    // Remise amount
    public double Tmbn { get; set; }    // Timbre %
    public decimal Tmbr { get; set; }   // Timbre amount
    public decimal Ttc { get; set; }    // Montant TTC / Net à payer
    public decimal Vers { get; set; }   // Versé
    public decimal Rest { get; set; }   // Reste

    public string Nom { get; set; } = string.Empty;
    public string NomE { get; set; } = string.Empty;
    public DateTime? DateE { get; set; }
    public string TimE { get; set; } = string.Empty;
    public int Nbr { get; set; }
}

/// <summary>
/// Sales line item matching [commande].
/// </summary>
public sealed class SaleLine
{
    public int Idc { get; set; }
    public string NmrF { get; set; } = string.Empty;
    public short Nbr { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Nomp { get; set; } = string.Empty;
    public decimal Pv { get; set; }
    public decimal Pa { get; set; }
    public double Qv { get; set; }
    public double Uv { get; set; }
    public double Mt { get; set; }
    public decimal Mont { get; set; }
    public decimal Profi { get; set; }
    public double Rmsc { get; set; }
    public decimal Pv1 { get; set; }
    public decimal Pv2 { get; set; }
    public double Lar { get; set; }
    public double Lan { get; set; }
    public double Uni { get; set; }
    public string Unim { get; set; } = "Pcs";
    public string Typ { get; set; } = "bon";
    public DateTime Dat { get; set; } = DateTime.Today;
}
