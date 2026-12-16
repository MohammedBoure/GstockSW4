namespace GStockSW4.Models;

public enum LicenseState
{
    Activated,
    Trial,
    Expired
}

/// <summary>
/// Runtime licensing status for the current workstation backed by [activation] and [trial].
/// </summary>
public sealed class LicenseStatus
{
    public LicenseState State { get; set; } = LicenseState.Trial;
    public string MachineId { get; set; } = string.Empty;
    public string ActivationCode { get; set; } = string.Empty;
    public ushort Stations { get; set; } = 1;
    public DateTime? ExpiryDate { get; set; }
    public DateTime? ActivatedAt { get; set; }
    public int TrialDaysRemaining { get; set; } = 15;
    public string Message { get; set; } = string.Empty;

    public bool IsUsable => State != LicenseState.Expired;
}
