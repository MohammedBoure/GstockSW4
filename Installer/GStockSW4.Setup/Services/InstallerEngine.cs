using System.Diagnostics;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using GStockSW4.Setup.Models;

namespace GStockSW4.Setup.Services;

public sealed record InstallExecutionResult(bool Success, string SummaryMessage, bool NeedsElevationRestart = false);

/// <summary>
/// Orchestrates installation, update/repair, network reconfiguration, and clean uninstallation
/// using the embedded payload archive without altering existing SQL Server data on upgrades.
/// </summary>
public static class InstallerEngine
{
    public const string PayloadResourceName = "GStockSW4.Setup.payload.zip";

    public static bool HasEmbeddedPayload()
    {
        return Assembly.GetExecutingAssembly().GetManifestResourceInfo(PayloadResourceName) != null;
    }

    public static (bool Ok, string Message) VerifyEmbeddedPayload()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(PayloadResourceName);
        if (stream == null)
            return (false, "Ressource payload.zip introuvable.");

        using var zip = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
        var entries = zip.Entries.Select(e => e.FullName.Replace('\\', '/')).ToHashSet(StringComparer.OrdinalIgnoreCase);

        var required = new[]
        {
            "GStockSW4.exe",
            "Assets/gstock.ico",
            "Assets/license_public.pem",
            "SQL/gstock.sql",
            "SQL/gstockalter.sql",
            "SQL/gstockdbalter.sql",
            "SQL/gstockviews.sql",
            "SQL/gstockinsert.sql"
        };

        var missing = required.Where(r => !entries.Contains(r)).ToList();
        if (missing.Count > 0)
            return (false, $"Fichiers manquants dans payload.zip : {string.Join(", ", missing)}");

        return (true, $"Payload valide ({zip.Entries.Count} fichiers)");
    }

    public static async Task<InstallExecutionResult> ExecuteAsync(
        InstallOptions options,
        IProgress<(int pct, string msg)> progress,
        CancellationToken ct = default)
    {
        if (options.Mode == SetupInstallMode.Uninstall)
            return await ExecuteUninstallAsync(options.InstallDir, progress, ct);

        progress.Report((5, "Préparation de l'installation..."));
        await StopRunningGStockProcessesAsync(ct);

        if (options.Mode != SetupInstallMode.ReconfigureNetwork)
        {
            await ExtractPayloadAsync(options.InstallDir, progress, ct);
            CopyUninstallerSelf(options.InstallDir);
        }
        else
        {
            progress.Report((50, "Conservation des fichiers programme existants..."));
        }

        if (options.Mode == SetupInstallMode.Server)
        {
            if (options.InitializeDatabaseIfMissing)
            {
                var sqlDir = Path.Combine(options.InstallDir, "SQL");
                await SqlNetworkConfigurator.EnsureDatabaseReadyAsync(
                    options.ServerAddress,
                    sqlDir,
                    progress,
                    ct);
            }

            if (options.ConfigureLanFirewallAndSql)
            {
                var lanRes = await SqlNetworkConfigurator.ConfigureLanAccessAsync(
                    options.ServerAddress,
                    options.SqlUser,
                    options.SqlPassword,
                    progress,
                    ct);

                if (lanRes.RequiresElevation)
                {
                    ShortcutAndRegistryService.SaveNetworkConfiguration(options);
                    ShortcutAndRegistryService.CreateShortcutsAndRegister(options);
                    return new InstallExecutionResult(
                        false,
                        lanRes.Message,
                        NeedsElevationRestart: true);
                }
            }
        }
        else if (options.Mode == SetupInstallMode.Client)
        {
            progress.Report((72, $"Test de connexion au serveur {options.ServerAddress}..."));
            var (ok, msg) = await SqlNetworkConfigurator.TestConnectionAsync(
                options.ServerAddress,
                options.DatabaseName,
                options.UseSqlAuth,
                options.SqlUser,
                options.SqlPassword,
                ct);

            if (!ok)
                throw new InvalidOperationException($"Connexion serveur impossible ({options.ServerAddress}) : {msg}");
        }

        progress.Report((92, "Enregistrement de la configuration réseau..."));
        if (options.Mode != SetupInstallMode.UpdateRepair)
        {
            ShortcutAndRegistryService.SaveNetworkConfiguration(options);
        }

        progress.Report((96, "Création des raccourcis et finalisation..."));
        ShortcutAndRegistryService.CreateShortcutsAndRegister(options);

        progress.Report((100, "Installation terminée avec succès."));
        var lanIp = EnvironmentDetector.GetPrimaryLanIpv4();
        var summary = options.Mode switch
        {
            SetupInstallMode.Server =>
                $"Poste Serveur installé dans :\n{options.InstallDir}\n\n" +
                $"Serveur SQL : {options.ServerAddress}\n" +
                $"Adresse IP LAN pour les Postes Clients : {lanIp},1433" +
                (options.UseSqlAuth && !string.IsNullOrWhiteSpace(options.SqlUser)
                    ? $"\nCompte SQL Réseau : {options.SqlUser}"
                    : string.Empty),
            SetupInstallMode.Client =>
                $"Poste Client connecté et installé dans :\n{options.InstallDir}\n\nServeur cible : {options.ServerAddress}",
            SetupInstallMode.UpdateRepair =>
                $"Mise à jour / Réparation terminée dans :\n{options.InstallDir}\nVos données et réglages ont été conservés.",
            _ =>
                $"Configuration réseau mise à jour.\nMode : {options.Mode} — Serveur : {options.ServerAddress}"
        };

        return new InstallExecutionResult(true, summary);
    }

    private static async Task ExtractPayloadAsync(
        string targetDir,
        IProgress<(int pct, string msg)> progress,
        CancellationToken ct)
    {
        Directory.CreateDirectory(targetDir);
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(PayloadResourceName)
            ?? throw new InvalidOperationException("Archive d'installation payload.zip manquante dans l'exécutable.");

        using var archive = new ZipArchive(stream, ZipArchiveMode.Read, leaveOpen: false);
        int total = Math.Max(1, archive.Entries.Count);
        int processed = 0;

        foreach (var entry in archive.Entries)
        {
            ct.ThrowIfCancellationRequested();
            processed++;

            var relPath = entry.FullName.Replace('/', Path.DirectorySeparatorChar);
            var destPath = Path.GetFullPath(Path.Combine(targetDir, relPath));

            // Zip Slip path traversal guard
            if (!destPath.StartsWith(Path.GetFullPath(targetDir), StringComparison.OrdinalIgnoreCase))
                continue;

            if (string.IsNullOrEmpty(entry.Name))
            {
                Directory.CreateDirectory(destPath);
                continue;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(destPath)!);
            await using var entryStream = entry.Open();
            await using var outStream = File.Create(destPath);
            await entryStream.CopyToAsync(outStream, ct);

            if (processed % 5 == 0 || processed == total)
            {
                int pct = 10 + (int)Math.Round(38.0 * processed / total);
                progress.Report((pct, $"Extraction des fichiers ({processed}/{total}) : {entry.Name}"));
            }
        }
    }

    private static void CopyUninstallerSelf(string installDir)
    {
        try
        {
            // Environment.ProcessPath is required in PublishSingleFile (Assembly.Location is empty)
            var currentExe = Environment.ProcessPath;
            if (string.IsNullOrWhiteSpace(currentExe) || !File.Exists(currentExe))
                return;

            var destExe = Path.Combine(installDir, "GStockSW4_Setup.exe");
            if (!string.Equals(Path.GetFullPath(currentExe), Path.GetFullPath(destExe), StringComparison.OrdinalIgnoreCase))
            {
                File.Copy(currentExe, destExe, overwrite: true);
            }
        }
        catch { }
    }

    private static async Task StopRunningGStockProcessesAsync(CancellationToken ct)
    {
        try
        {
            foreach (var proc in Process.GetProcessesByName("GStockSW4"))
            {
                try
                {
                    proc.CloseMainWindow();
                    await Task.Delay(300, ct);
                    if (!proc.HasExited)
                        proc.Kill(entireProcessTree: true);
                }
                catch { }
                finally { proc.Dispose(); }
            }
        }
        catch { }
    }

    private static async Task<InstallExecutionResult> ExecuteUninstallAsync(
        string installDir,
        IProgress<(int pct, string msg)> progress,
        CancellationToken ct)
    {
        progress.Report((15, "Arrêt de GStockSW4 si en cours d'exécution..."));
        await StopRunningGStockProcessesAsync(ct);

        progress.Report((45, "Suppression des raccourcis et clés système..."));
        ShortcutAndRegistryService.RemoveShortcutsAndRegistry();

        progress.Report((75, "Suppression des fichiers programme..."));
        if (!string.IsNullOrWhiteSpace(installDir) && Directory.Exists(installDir))
        {
            var selfPath = Environment.ProcessPath ?? string.Empty;
            foreach (var file in Directory.EnumerateFiles(installDir, "*", SearchOption.AllDirectories))
            {
                ct.ThrowIfCancellationRequested();
                if (string.Equals(Path.GetFullPath(file), Path.GetFullPath(selfPath), StringComparison.OrdinalIgnoreCase))
                    continue;
                try { File.Delete(file); } catch { }
            }
        }

        progress.Report((100, "Désinstallation terminée."));
        return new InstallExecutionResult(
            true,
            "GStockSW4 a été désinstallé proprement.\nVotre base de données SQL Server [gstock] a été conservée par sécurité.");
    }
}
