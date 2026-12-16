namespace GStockSW4.Models;

/// <summary>
/// Delivery truck / sector record matching SQL Server table [camion].
/// </summary>
public sealed class Truck
{
    public string Idca { get; set; } = string.Empty;
    public string Matricule { get; set; } = string.Empty;
    public string Driver { get; set; } = string.Empty;
    public string Seller { get; set; } = string.Empty;
    public string Teld { get; set; } = string.Empty;
    public string Tels { get; set; } = string.Empty;
    public string Tel { get; set; } = string.Empty;
    public string Rc { get; set; } = string.Empty;
    public string Mf { get; set; } = string.Empty;
    public string Ai { get; set; } = string.Empty;
    public int Nb { get; set; }
    public string Mob1 { get; set; } = string.Empty;
    public string Mob2 { get; set; } = string.Empty;
    public string Adr2 { get; set; } = string.Empty;
    public string Emailp { get; set; } = string.Empty;
    public string Emailw { get; set; } = string.Empty;
    public string Websit { get; set; } = string.Empty;
    public string Compt { get; set; } = string.Empty;
    public string Pic1 { get; set; } = string.Empty;
}
