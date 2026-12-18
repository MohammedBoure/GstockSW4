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
            return await ExecuteUninstallAsync(options, progress, ct);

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
        foreach (var procName in new[] { "GStockSW4", "GStockSW4.McpServer" })
        {
            try
            {
                foreach (var proc in Process.GetProcessesByName(procName))
                {
                    try
                    {
                        proc.CloseMainWindow();
                        await Task.Delay(250, ct);
                        if (!proc.HasExited)
                            proc.Kill(entireProcessTree: true);
                    }
                    catch { }
                    finally { proc.Dispose(); }
                }
            }
            catch { }
        }
    }

    private static async Task<InstallExecutionResult> ExecuteUninstallAsync(
        InstallOptions options,
        IProgress<(int pct, string msg)> progress,
        CancellationToken ct)
    {
        var summaryParts = new List<string>();

        progress.Report((12, "Arrêt des processus GStockSW4..."));
        await StopRunningGStockProcessesAsync(ct);

        if (options.DeleteDatabaseOnUninstall)
        {
            progress.Report((30, $"Suppression de la base SQL [{options.DatabaseName}] sur {options.ServerAddress}..."));
            var (dropped, dbMsg) = await SqlNetworkConfigurator.DropDatabaseIfExistsAsync(
                options.ServerAddress,
                options.DatabaseName,
                ct);
            summaryParts.Add(dbMsg);
            if (!dropped && dbMsg.StartsWith("Impossible", StringComparison.OrdinalIgnoreCase))
            {
                summaryParts.Add("Avertissement : vérifiez les droits SQL Administrateur.");
            }
        }
        else
        {
            summaryParts.Add($"Base SQL [{options.DatabaseName}] conservée sur le poste.");
        }

        progress.Report((52, "Suppression des raccourcis et clés système..."));
        ShortcutAndRegistryService.RemoveShortcutsAndRegistry();

        if (options.PurgeAllAppDataAndConfig)
        {
            progress.Report((68, "Suppression des réglages, journaux, sauvegardes et pare-feu..."));
            ShortcutAndRegistryService.RemoveAllLocalDataAndFirewall();
            summaryParts.Add("Données locales (AppData / ProgramData / Registre / Pare-feu) supprimées.");
        }

        progress.Report((84, "Suppression des fichiers du programme..."));
        var installDir = options.InstallDir;
        bool deferredSelfDelete = false;
        if (!string.IsNullOrWhiteSpace(installDir) && Directory.Exists(installDir))
        {
            var selfPath = Environment.ProcessPath ?? string.Empty;
            var fullInstallDir = Path.GetFullPath(installDir);
            foreach (var file in Directory.EnumerateFiles(fullInstallDir, "*", SearchOption.AllDirectories))
            {
                ct.ThrowIfCancellationRequested();
                if (!string.IsNullOrWhiteSpace(selfPath) &&
                    string.Equals(Path.GetFullPath(file), Path.GetFullPath(selfPath), StringComparison.OrdinalIgnoreCase))
                {
                    deferredSelfDelete = true;
                    continue;
                }
                try { File.Delete(file); } catch { }
            }

            foreach (var sub in Directory.EnumerateDirectories(fullInstallDir, "*", SearchOption.AllDirectories)
                         .OrderByDescending(d => d.Length))
            {
                try { Directory.Delete(sub, recursive: false); } catch { }
            }

            if (!deferredSelfDelete)
            {
                try { Directory.Delete(fullInstallDir, recursive: true); } catch { }
            }
            else
            {
                ScheduleDeferredSelfCleanup(selfPath, fullInstallDir);
            }
            summaryParts.Add($"Dossier programme supprimé : {installDir}");
        }

        progress.Report((100, "Désinstallation complète terminée."));
        return new InstallExecutionResult(true, string.Join("\n", summaryParts));
    }

    private static void ScheduleDeferredSelfCleanup(string selfExePath, string installDir)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(selfExePath)) return;
            var cmd = $"/c ping 127.0.0.1 -n 3 > nul & del /f /q \"{selfExePath}\" & rmdir /s /q \"{installDir}\"";
            Process.Start(new ProcessStartInfo("cmd.exe", cmd)
            {
                CreateNoWindow = true,
                UseShellExecute = false,
                WindowStyle = ProcessWindowStyle.Hidden
            });
        }
        catch { }
    }
}
