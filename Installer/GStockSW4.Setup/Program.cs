using System.Windows.Forms;
using GStockSW4.Setup.Services;
using GStockSW4.Setup.UI;

namespace GStockSW4.Setup;

internal static class Program
{
    [STAThread]
    static int Main(string[] args)
    {
        ApplicationConfiguration.Initialize();

        if (args.Any(a => string.Equals(a, "--verify-installer", StringComparison.OrdinalIgnoreCase)))
        {
            return VerifyInstallerAsync().GetAwaiter().GetResult();
        }

        int capIdx = Array.FindIndex(args, a => string.Equals(a, "--capture-wizard", StringComparison.OrdinalIgnoreCase));
        if (capIdx >= 0 && capIdx + 1 < args.Length)
        {
            using var wiz = new SetupWizardForm();
            wiz.CaptureWizardScreenshots(args[capIdx + 1]);
            return 0;
        }

        bool uninstall = args.Any(a => string.Equals(a, "--uninstall", StringComparison.OrdinalIgnoreCase));
        Application.Run(new SetupWizardForm(uninstall));
        return 0;
    }

    private static async Task<int> VerifyInstallerAsync()
    {
        using var ico = EmbeddedAssetLoader.LoadAppIcon();
        if (ico == null)
            throw new InvalidOperationException("Embedded gstock.ico missing.");

        using var logo = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.logo.png");
        if (logo == null)
            throw new InvalidOperationException("Embedded logo.png missing.");

        using var footer = EmbeddedAssetLoader.LoadImage("GStockSW4.Setup.footer.png");
        if (footer == null)
            throw new InvalidOperationException("Embedded footer.png missing.");

        var (ok, payloadMsg) = InstallerEngine.VerifyEmbeddedPayload();
        if (!ok)
            throw new InvalidOperationException($"Payload verification failed: {payloadMsg}");

        var existing = EnvironmentDetector.DetectExistingInstall();
        var sqlInstances = EnvironmentDetector.DetectLocalSqlInstances();
        var dbs = SqlNetworkConfigurator.DetectInstancesWithGstockDatabase(sqlInstances);
        _ = await LanServerScanner.ScanAsync(timeoutMs: 300);

        using (var splash = new SetupSplashProgressForm("Vérification Splash GStockSW4"))
        {
            splash.UpdateProgress(50, "Test de la fenêtre de chargement...");
        }

        Console.WriteLine($"INSTALLER_VERIFY_OK: Icon=OK, Branding=OK, {payloadMsg}, SqlInstances={sqlInstances.Count}, GstockDbCount={dbs.Count}, ExistingInstalled={existing.IsInstalled}");
        return 0;
    }
}
