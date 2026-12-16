# GStockSW4

C# (.NET 10 WinForms) UI and SQL Server backend reconstruction of `GStock.exe`.

- `GStockSW4.sln` / `GStockSW4.csproj`: .NET 10 WinForms solution and project (`Microsoft.Data.SqlClient`, `Dapper`).
- `Program.cs`: Application entry point (`--verify-layer1`, `--verify-layer2`, `--verify-layer3`, `--verify-layer4`, `--verify-ui`, and `--capture-screens` supported).
- `Assets/`: Extracted UI images (417 files, including RGBA transparent PNG conversions) and bundled TTF fonts (34 files).
- `Controls/`: Custom WinForms controls matching Delphi VCL/TMS components.
- `Models/`: POCO models mapped to SQL Server `gstock` tables (Accounts, Company, Settings, Logs, Dashboard, Products, Barcodes, Stock Valuation, Clients, Suppliers, Trucks, Credit Movements, Sales, Purchases, POS, Promo & Casse, Product History, Truck Loading/Returns, Cash Entries, Expenses/Fixed Charges, Financial Summaries).
- `Data/`: Dapper/SqlClient repositories (`SqlConnectionFactory`, `AccountRepository`, `CompanyRepository`, `SettingsRepository`, `LogRepository`, `DashboardRepository`, `CatalogRepository`, `ProductRepository`, `ClientRepository`, `SupplierRepository`, `TruckRepository`, `StockHelper`, `DocumentNumberService`, `SalesRepository`, `PurchaseRepository`, `PosRepository`, `PromoCasseRepository`, `ProductHistoryRepository`, `TruckLoadingRepository`, `CashRegisterRepository`, `ExpenseRepository`, `StatisticsRepository`).
- `Services/`: Navigation, database configuration, and `SessionService` state management.
- `Views/`: Shell (`MainForm`), 27 modular `UserControl` pages, and 61 secondary forms & dialogs.
