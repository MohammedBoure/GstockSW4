# Services Directory

Application services and configuration for navigation, database settings, user session management, and printing:

- `INavigationService.cs`: Interface for page navigation and modal form launching.
- `NavigationService.cs`: Singleton navigation service connecting Ribbon actions, pages, and secondary forms.
- `DatabaseSettings.cs`: SQL Server connection string configuration (`.\SQLEXPRESS`, `%AppData%\GStockSW4\server.cfg`, or `GSTOCK_CONNECTION_STRING` env var).
- `SessionService.cs`: Singleton session state managing SQL connectivity, authenticated `Account`, `CompanyInfo`, `AppSettings`, and audit log events.
- `BarcodeRenderer.cs`: Pure GDI+ Code-39 barcode encoder and ticket bitmap generator (`4x2`, `5x3`, `5.8x4.3`).
- `PrintService.cs`: PrintDocument & PrintPreviewDialog engine for sales/purchase invoices, POS thermal receipts, truck slips, catalogs, delivery bordereaux, and barcode tickets.
- `HardwareIdService.cs`: Deterministic Windows hardware fingerprint generator (`XXXX-XXXX-XXXX-XXXX`).
- `LicenseCrypto.cs`: Public-key-only ECDSA P-256 verification for `GS4-` activation keys.
- `LicenseService.cs`: Singleton trial and activation state evaluator bound to `MainForm` and `ActivationForm`.
