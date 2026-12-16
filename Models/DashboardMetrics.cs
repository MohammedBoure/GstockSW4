namespace GStockSW4.Models;

/// <summary>
/// Aggregated KPI counts and balances displayed on PageHome.
/// </summary>
public sealed class DashboardMetrics
{
    public int FactureCount { get; set; }
    public int VenteCount { get; set; }
    public int ProductCount { get; set; }
    public int AchatCount { get; set; }
    public int ClientCount { get; set; }
    public int FournisseurCount { get; set; }
    public decimal CaisseBalance { get; set; }
}
