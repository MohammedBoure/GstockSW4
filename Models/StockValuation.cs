namespace GStockSW4.Models;

/// <summary>
/// Aggregated inventory valuation in Purchase, Wholesale, and Retail prices.
/// </summary>
public sealed class StockValuation
{
    public decimal TotalAchat { get; set; }
    public decimal TotalGros { get; set; }
    public decimal TotalDetail { get; set; }
    public int ProductCount { get; set; }
}
