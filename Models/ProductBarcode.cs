namespace GStockSW4.Models;

/// <summary>
/// Product barcode entry matching SQL Server table [pref].
/// </summary>
public sealed class ProductBarcode
{
    public int Id { get; set; }
    public string Idref { get; set; } = string.Empty;
    public string Codeb { get; set; } = string.Empty;
    public string Main { get; set; } = "0";
}
