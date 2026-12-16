namespace GStockSW4.Models;

/// <summary>
/// Company profile record matching SQL Server table [company].
/// </summary>
public sealed class CompanyInfo
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Nom { get; set; } = string.Empty;
    public string Adr { get; set; } = string.Empty;
    public string Rc { get; set; } = string.Empty;
    public string Mf { get; set; } = string.Empty;
    public string Nart { get; set; } = string.Empty;
    public string Tel { get; set; } = string.Empty;
    public byte[]? Photo { get; set; }
    public byte[]? Photo2 { get; set; }
    public string Fax { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Website { get; set; } = string.Empty;
    public string Capital { get; set; } = string.Empty;
    public string Mob1 { get; set; } = string.Empty;
    public string Mob2 { get; set; } = string.Empty;
    public string Nis { get; set; } = string.Empty;
    public string Stt { get; set; } = string.Empty;
    public string Bnq { get; set; } = string.Empty;
    public string Typbnq { get; set; } = string.Empty;
    public DateTime? Startdat { get; set; }
}
