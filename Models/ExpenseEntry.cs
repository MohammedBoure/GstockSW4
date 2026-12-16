namespace GStockSW4.Models;

/// <summary>
/// Variable operating expense entry matching [frais].
/// </summary>
public sealed class ExpenseEntry
{
    public int Id { get; set; }
    public string Desi { get; set; } = string.Empty;
    public string Typ { get; set; } = "Dépense";
    public DateTime Dat { get; set; } = DateTime.Today;
    public double Qte { get; set; } = 1;
    public decimal Prix { get; set; }
    public decimal Mon { get; set; }
    public string Tim { get; set; } = string.Empty;
}

/// <summary>
/// Fixed / recurring overhead expense entry matching [recup].
/// </summary>
public sealed class FixedExpenseEntry
{
    public int Id { get; set; }
    public string Desi { get; set; } = string.Empty;
    public string Typ { get; set; } = string.Empty;
    public decimal Mon { get; set; }
    public string Per { get; set; } = string.Empty;
    public string Jrso { get; set; } = "30";
    public DateTime Dat { get; set; } = DateTime.Today;
    public string Tim { get; set; } = string.Empty;
    public string Pernom { get; set; } = "Mensuel";
}
