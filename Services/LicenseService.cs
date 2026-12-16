using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Services;

/// <summary>
/// Evaluates hardware-bound ECDSA P-256 activation keys and manages the grace trial period.
/// </summary>
public sealed class LicenseService
{
    private readonly LicenseRepository _repo = new();

    public static LicenseService Instance { get; } = new();

    public LicenseStatus CurrentStatus { get; private set; } = new()
    {
        State = LicenseState.Trial,
        TrialDaysRemaining = 15,
        Message = "Période d'essai"
    };

    public event EventHandler? StatusChanged;

    public async Task<LicenseStatus> EvaluateAsync()
    {
        var machineId = HardwareIdService.GetMachineId();
        var status = new LicenseStatus
        {
            MachineId = machineId
        };

        try
        {
            var saved = await _repo.GetSavedActivationAsync(machineId);
            if (saved != null)
            {
                var verify = LicenseCrypto.VerifyKey(machineId, saved.Value.ActivationCode);
                if (verify.Valid)
                {
                    status.State = LicenseState.Activated;
                    status.ActivationCode = saved.Value.ActivationCode;
                    status.Stations = verify.Stations;
                    status.ExpiryDate = verify.ExpiryDate;
                    status.ActivatedAt = saved.Value.ActivatedAt;
                    status.Message = verify.ExpiryDate.HasValue
                        ? $"Activé ({verify.Stations} poste(s) - expire le {verify.ExpiryDate:dd/MM/yyyy})"
                        : $"Activé (Permanent - {verify.Stations} poste(s))";

                    CurrentStatus = status;
                    StatusChanged?.Invoke(this, EventArgs.Empty);
                    return status;
                }
            }

            var (days, startDate) = await _repo.GetOrInitTrialAsync(15);
            if (DateTime.Today < startDate.Date)
            {
                status.State = LicenseState.Expired;
                status.TrialDaysRemaining = 0;
                status.Message = "Horloge système incohérente — activation requise.";
            }
            else
            {
                var elapsed = (int)(DateTime.Today - startDate.Date).TotalDays;
                var remaining = Math.Max(0, days - elapsed);
                if (remaining > 0)
                {
                    status.State = LicenseState.Trial;
                    status.TrialDaysRemaining = remaining;
                    status.Message = $"Version d'essai : {remaining} jour(s) restant(s)";
                }
                else
                {
                    status.State = LicenseState.Expired;
                    status.TrialDaysRemaining = 0;
                    status.Message = "Période d'essai expirée — veuillez activer votre licence.";
                }
            }
        }
        catch (Exception ex)
        {
            status.State = LicenseState.Trial;
            status.TrialDaysRemaining = 15;
            status.Message = $"Vérification hors ligne : {ex.Message}";
        }

        CurrentStatus = status;
        StatusChanged?.Invoke(this, EventArgs.Empty);
        return status;
    }

    public async Task<(bool Success, string Message)> ActivateAsync(string licenseKey)
    {
        var machineId = HardwareIdService.GetMachineId();
        var clean = (licenseKey ?? string.Empty).Trim();
        var check = LicenseCrypto.VerifyKey(machineId, clean);
        if (!check.Valid)
        {
            return (false, check.Error);
        }

        await _repo.SaveActivationAsync(machineId, clean, check.Stations);
        await EvaluateAsync();
        return (true, CurrentStatus.Message);
    }
}
