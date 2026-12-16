# GStockSW4

C# (.NET 10 WinForms) UI and SQL Server backend reconstruction of `GStock.exe` — all 5 architectural layers completed (`MainForm` + 27 Pages + 62 Forms/Dialogs).

- `GStockSW4.sln` / `GStockSW4.csproj`: .NET 10 WinForms solution and project (`Microsoft.Data.SqlClient`, `Dapper`).
- `Program.cs`: Application entry point supporting `--verify-layer1`..`--verify-layer5`, `--verify-ui`, and `--capture-screens`.
- `Assets/`: Extracted UI images (417 files, including RGBA transparent PNG conversions) and bundled TTF fonts (34 files).
- `Controls/`: Custom WinForms controls matching Delphi VCL/TMS components.
- `Models/`: POCO models mapped to SQL Server `gstock` tables across all 5 layers (22 files).
- `Data/`: Dapper/SqlClient repositories (`SqlConnectionFactory`, `AccountRepository`, `CompanyRepository`, `SettingsRepository`, `LogRepository`, `DashboardRepository`, `CatalogRepository`, `ProductRepository`, `ClientRepository`, `SupplierRepository`, `TruckRepository`, `StockHelper`, `DocumentNumberService`, `SalesRepository`, `PurchaseRepository`, `PosRepository`, `PromoCasseRepository`, `ProductHistoryRepository`, `TruckLoadingRepository`, `CashRegisterRepository`, `ExpenseRepository`, `StatisticsRepository`, `TableRepository`).
- `Services/`: `NavigationService`, `DatabaseSettings`, `SessionService`, `BarcodeRenderer`, and `PrintService`.
- `Views/`: Shell (`MainForm`), 27 modular `UserControl` pages, and 62 secondary forms & dialogs (100% wired).
