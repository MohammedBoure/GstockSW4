namespace GStockSW4.Models;

/// <summary>
/// Aggregated revenue, expenses, taxes, credits, and profit metrics for [PageDepenses] and [PageInventaire].
/// </summary>
public sealed class PeriodFinancialSummary
{
    public decimal TotalVente { get; set; }
    public decimal VenteFacture { get; set; }
    public decimal VenteComptoir { get; set; }
    public decimal VenteCamion { get; set; }
    public decimal TotalAchat { get; set; }
    public decimal Difference => TotalVente - TotalAchat;

    public decimal FraisDepenses { get; set; }
    public decimal ChargesFixe { get; set; }
    public decimal PerteProcas { get; set; }

    public decimal RemiseVente { get; set; }
    public decimal RemiseComptoir { get; set; }
    public decimal RemiseCamion { get; set; }
    public decimal RemiseTotal => RemiseVente + RemiseComptoir + RemiseCamion;

    public decimal TvaVente { get; set; }
    public decimal TvaAchat { get; set; }
    public decimal AvoirTotal { get; set; }
    public decimal CreditsEntrants { get; set; }
    public decimal CreditsSortants { get; set; }

    public decimal RecetteNet => TotalVente - CreditsSortants + CreditsEntrants;
    public decimal NetMoinsDepenses => RecetteNet - FraisDepenses - ChargesFixe;
    public decimal Benefice { get; set; }
    public decimal BeneficeNet => Benefice - FraisDepenses - ChargesFixe - PerteProcas;
}

/// <summary>
/// Product sales/purchases cumulative metrics for [PageStatsProduits].
/// </summary>
public sealed class ProductStatSummary
{
    public string Idref { get; set; } = string.Empty;
    public string Desi { get; set; } = string.Empty;
    public double SoldQty { get; set; }
    public decimal SoldAmount { get; set; }
    public double BoughtQty { get; set; }
    public decimal BoughtAmount { get; set; }
}

/// <summary>
/// Consolidated credit summary row for Clients, Suppliers, and Trucks on [PageFournisseurs].
/// </summary>
public sealed class CreditOverviewRow
{
    public string Code { get; set; } = string.Empty;
    public string Raison { get; set; } = string.Empty;
    public decimal Mon { get; set; }
    public decimal Ver { get; set; }
    public decimal Res { get; set; }
    public decimal Cred { get; set; }
}
