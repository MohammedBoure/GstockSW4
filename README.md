# GStockSW4

C# (.NET 10 WinForms) UI and SQL Server backend reconstruction of `GStock.exe` — all 5 architectural layers plus ECDSA P-256 hardware-bound licensing completed (`MainForm` + 27 Pages + 63 Forms/Dialogs).

- `GStockSW4.sln` / `GStockSW4.csproj`: .NET 10 WinForms solution and project (`Microsoft.Data.SqlClient`, `Dapper`).
- `Program.cs`: Application entry point supporting `--verify-layer1`..`--verify-layer5`, `--verify-license`, `--verify-ui`, and `--capture-screens`.
- `Assets/`: Extracted UI images, bundled TTF fonts, and public ECDSA P-256 verification key (`license_public.pem`).
- `Controls/`: Custom WinForms controls matching Delphi VCL/TMS components.
- `Models/`: POCO models mapped to SQL Server `gstock` tables across all layers & licensing (`LicenseInfo`).
- `Data/`: Dapper/SqlClient repositories across all 5 layers plus `LicenseRepository`.
- `Services/`: `NavigationService`, `DatabaseSettings`, `SessionService`, `BarcodeRenderer`, `PrintService`, `HardwareIdService`, `LicenseCrypto`, and `LicenseService`.
- `Views/`: Shell (`MainForm`), 27 modular `UserControl` pages, and 63 secondary forms & dialogs.
