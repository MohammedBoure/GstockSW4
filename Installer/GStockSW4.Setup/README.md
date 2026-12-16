# GStockSW4.Setup

Smart self-contained single-file installer for `GStockSW4`:

- `GStockSW4.Setup.csproj`: Project configuration embedding `gstock.ico`, branding images, and `Embedded/payload.zip`.
- `Program.cs`: Entry point handling GUI installation, `--uninstall`, and `--verify-installer`.
- `Models/InstallOptions.cs`: Installation modes (`Server`, `Client`, `UpdateRepair`, `ReconfigureNetwork`, `Uninstall`), detected SQL/install models, and configuration options.
- `Services/EnvironmentDetector.cs`: Detects existing `GStockSW4` installations, local SQL Server instances, saved network configs, and Administrator elevation status.
- `Services/LanServerScanner.cs`: Discovers `GStock` Server beacons (UDP `45890`) and SQL Server Browser nodes (UDP `1434`) across local subnets.
- `Services/SqlNetworkConfigurator.cs`: Provisions database `[gstock]` from bundled SQL scripts if absent, enables SQL TCP/IP `1433`, Mixed Mode, `SQLBrowser`, LAN SQL login, and Windows Firewall rules.
- `Services/ShortcutAndRegistryService.cs`: Saves DPAPI-encrypted `network.json`, creates Desktop & Start Menu shortcuts using `gstock.ico`, and registers Windows Uninstall metadata.
- `Services/InstallerEngine.cs`: Orchestrates payload extraction, SQL/network configuration, updates, and safe uninstallation.
- `UI/EmbeddedAssetLoader.cs`: Loads embedded `gstock.ico`, `logo.png`, and `footer.png` resources.
- `UI/SetupSplashProgressForm.cs`: GStock-branded frameless loading window (`795x500` with bottom progress bar) displayed during installation.
- `UI/SetupWizardForm.cs`: Interactive smart wizard for choosing Serveur/Client/Update/Reconfigure/Uninstall modes and running installation.
