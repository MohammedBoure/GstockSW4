# Services Directory

Application services and configuration for navigation, LAN database settings, discovery, user session management, printing, and licensing:

- `INavigationService.cs`: Interface for page navigation and modal form launching.
- `NavigationService.cs`: Singleton navigation service connecting Ribbon actions, pages, and secondary forms.
- `DatabaseSettings.cs`: Network & SQL Server configuration (`NetworkRole`, `NetworkConfig`, DPAPI `LocalMachine` password encryption in `%AppData%\GStockSW4\network.json` / `%ProgramData%\GStockSW4\network.json`, `MultipleActiveResultSets=True`, `ConnectRetryCount=3`, and backwards-compatible `server.cfg`).
- `LanDiscoveryService.cs`: UDP LAN Server Beacon (`45890`) and Client scanner combining GStock beacon replies with SQL Server Browser (`UDP 1434`) discovery.
- `SessionService.cs`: Singleton session state managing SQL connectivity, continuous health checks (`CheckHealthAsync`), authenticated `Account`, `CompanyInfo`, `AppSettings`, and audit log events.
- `BarcodeRenderer.cs`: Pure GDI+ Code-39 barcode encoder and ticket bitmap generator (`4x2`, `5x3`, `5.8x4.3`).
- `PrintService.cs`: PrintDocument & PrintPreviewDialog engine for sales/purchase invoices, POS thermal receipts, truck slips, catalogs, delivery bordereaux, and barcode tickets.
- `DatabaseBackupService.cs`: Full SQL Server `.bak` backup and restore service (`SINGLE_USER` rollback, auto-staging via SQL default backup dir, pool clearing).
- `HardwareIdService.cs`: Deterministic Windows hardware fingerprint generator (`XXXX-XXXX-XXXX-XXXX`).
- `LicenseCrypto.cs`: Public-key-only ECDSA P-256 verification for `GS4-` activation keys.
- `LicenseService.cs`: Singleton trial and activation state evaluator bound to `MainForm` and `ActivationForm`.
- `UserPermissionsService.cs`: Granular per-user module and financial/delete permission store (`%ProgramData%\GStockSW4\permissions.json`) enforced across `MainForm`, `OfficePager`, `PageHome`, `PosCounterForm`, `PageModifierCommande`, `PageModifierProduit`, and `ProductListForm`.
- `AgentUiController.cs`: Thread-safe UI navigation, control inspection/value setting/clicking, grid reading, and screenshot controller for `MainForm` and open secondary forms.
- `AgentBridgeService.cs`: Local `NamedPipeServerStream` (`GStockSW4.AgentBridge.v1`, `CurrentUserOnly`) exposing `AgentUiController` to `GStockSW4.McpServer`.
- `Hardware/`: POS & peripheral hardware services (`HardwareSettings`, `ScaleBarcodeParser`, `RawPrinterService`, `AclasScaleService`, `SerialHardwareService`).
