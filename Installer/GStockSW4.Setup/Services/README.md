# Installer Services

- `EnvironmentDetector.cs`: Detects existing `GStockSW4` installations, local SQL Server instances, saved network configs, and Administrator elevation.
- `LanServerScanner.cs`: Scans the LAN for active `GStock` beacons (UDP `45890`) and SQL Server Browser services (UDP `1434`).
- `SqlNetworkConfigurator.cs`: Creates and seeds `[gstock]` database from bundled SQL scripts when absent, detects/drops `[gstock]` when requested on server uninstall, and configures TCP/IP `1433`, Mixed Mode, `SQLBrowser`, LAN SQL login, and firewall rules.
- `ShortcutAndRegistryService.cs`: Saves DPAPI-encrypted `network.json`, creates Desktop/Start Menu shortcuts with `gstock.ico`, writes HKCU/HKLM Uninstall entries, and cleans local AppData/ProgramData/firewall rules on full uninstall.
- `InstallerEngine.cs`: Extracts `payload.zip`, manages updates/repairs/reconfiguration/full-system uninstall, and drives installation progress.
