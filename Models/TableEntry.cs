namespace GStockSW4.Models;

/// <summary>
/// Restaurant/POS table assignment record matching [tabl].
/// </summary>
public sealed class TableEntry
{
    public int Id { get; set; }
    public string Tablnbr { get; set; } = string.Empty;
    public string Floor { get; set; } = "Etage 01";
    public string Comptoir { get; set; } = "1";
}

/// <summary>
/// Customer loyalty card entry matching [cartf].
/// </summary>
public sealed class LoyaltyCardEntry
{
    public int Id { get; set; }
    public string Nclient { get; set; } = string.Empty;
    public int Ncoun { get; set; }
    public int Nbr { get; set; }
    public decimal Nmon { get; set; }
    public decimal Mon { get; set; }
    public DateTime Dat { get; set; } = DateTime.Today;
    public string Tim { get; set; } = string.Empty;
    public bool Act { get; set; } = true;
}
