namespace GStockSW4.Models;

/// <summary>
/// Purchase document header combining [recu], [cal], and [fournisseur] fields.
/// </summary>
public sealed class PurchaseDocument
{
    public string NmrR { get; set; } = string.Empty;
    public int Idr { get; set; }
    public string Ref { get; set; } = string.Empty;
    public DateTime DateR { get; set; } = DateTime.Today;
    public DateTime Date_r => DateR;
    public string Tim { get; set; } = string.Empty;

    public string Nfour { get; set; } = "0001";
    public string Raison { get; set; } = string.Empty;
    public string Typ { get; set; } = "bon"; // "bon", "Facture", "CMD"
    public string Typ2 { get; set; } = string.Empty;
    public string Etat { get; set; } = "Payé";
    public string Paie { get; set; } = "Espèce";
    public string Liv { get; set; } = string.Empty;
    public string Tex { get; set; } = string.Empty;

    public decimal Mont { get; set; }
    public double Tvan { get; set; }
    public decimal Tva { get; set; }
    public double Remise { get; set; }
    public decimal Rms { get; set; }
    public double Tmbn { get; set; }
    public decimal Tmbr { get; set; }
    public decimal Ttc { get; set; }
    public decimal Vers { get; set; }
    public decimal Rest { get; set; }

    public string Nom { get; set; } = string.Empty;
    public string NomE { get; set; } = string.Empty;
    public DateTime? DateE { get; set; }
    public string TimE { get; set; } = string.Empty;
    public int Nbr { get; set; }
}

/// <summary>
/// Purchase line item matching [entre].
/// </summary>
public sealed class PurchaseLine
{
    public int Ide { get; set; }
    public string NmrR { get; set; } = string.Empty;
    public int Nbr { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Nomp { get; set; } = string.Empty;
    public decimal Pe { get; set; }
    public double Qe { get; set; }
    public double Ue { get; set; }
    public decimal Mt { get; set; }
    public decimal Mont { get; set; }
    public double Rms { get; set; }
    public decimal Pv1 { get; set; }
    public decimal Pv2 { get; set; }
    public double Lar { get; set; }
    public double Lan { get; set; }
    public double Uni { get; set; }
    public string Typ { get; set; } = "bon";
    public DateTime Dat { get; set; } = DateTime.Today;
}
