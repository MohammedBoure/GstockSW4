namespace GStockSW4.Models;

/// <summary>
/// Global application settings matching SQL Server table [sett].
/// </summary>
public sealed class AppSettings
{
    public int Id { get; set; }
    public int Tva { get; set; } = 19;
    public int Remise { get; set; }
    public bool Remisecheck { get; set; }
    public bool Vimg { get; set; }
    public bool Aimg { get; set; }
    public bool Cimg { get; set; }
    public bool Rimg { get; set; }
    public bool Vbar { get; set; }
    public bool Abar { get; set; }
    public bool Cbar { get; set; }
    public bool Rbar { get; set; }
    public string Refcode { get; set; } = string.Empty;
    public string Cbcode { get; set; } = string.Empty;
    public string Refachat { get; set; } = string.Empty;
    public string Ver { get; set; } = "1";
    public bool Pf10 { get; set; }
    public bool Pf102 { get; set; }
    public bool Pf103 { get; set; }
    public string Dest { get; set; } = "1";
    public string Minus { get; set; } = "0";
    public bool Lock { get; set; }
    public string Sav { get; set; } = "0";
    public string Paper { get; set; } = "A4";
    public string Uni { get; set; } = "No Unité";
    public string Logo { get; set; } = "Oui";
    public int Tmb { get; set; }
    public bool Arfr { get; set; }
}
