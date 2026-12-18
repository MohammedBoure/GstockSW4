# Data Directory

SQL Server repository layer using `Microsoft.Data.SqlClient` and `Dapper` against database `gstock`:

- `SqlConnectionFactory.cs`: Creates and tests SQL Server connections using `DatabaseSettings`.
- `AccountRepository.cs`: User authentication, listing, and CRUD on `[account]`.
- `CompanyRepository.cs`: Reads and saves company profile and logo on `[company]`.
- `SettingsRepository.cs`: Reads and saves application settings on `[sett]`.
- `LogRepository.cs`: Reads, searches, inserts, and clears audit logs on `[log]`.
- `DashboardRepository.cs`: Computes live KPI counts and cash balance for `PageHome`.
- `CatalogRepository.cs`: CRUD for `tunit`, `typmark`, `fammi`, `fammi2`, and `Tgroupe`.
- `ProductRepository.cs`: Full product lifecycle (`product`, `pref`, `hisprod`, `prodhis`) and stock valuation.
- `ClientRepository.cs`: Client CRUD (`client`, `cartf`) and credit/payment ledger (`credit`, `caisse`).
- `SupplierRepository.cs`: Supplier CRUD (`fournisseur`) and credit/payment ledger (`fcredit`, `caisse`).
- `TruckRepository.cs`: Truck CRUD (`camion`) and credit/payment ledger (`ccredit`, `caisse`).
- `StockHelper.cs`: Shared transactional stock quantity adjustment (with `UPDLOCK, ROWLOCK`) and line total calculations for `[product]`.
- `DocumentNumberService.cs`: Concurrency-safe sequential document numbering backed by `[idnum]` and `[pos_station_seq]` with `sp_getapplock`, `UPDLOCK/HOLDLOCK`, and `OUTPUT INSERTED`.
- `SalesRepository.cs`: Sales lifecycle (`facture`, `cal`, `commande`, `credit`, `caisse`, `log`) with stock deduction/reversal.
- `PurchaseRepository.cs`: Purchase lifecycle (`recu`, `cal`, `entre`, `prodhis`, `fcredit`, `caisse`, `log`) with stock & cost updates.
- `PosRepository.cs`: POS counter receipts (`bon*`, `comptoir*`), favorites (`TFav`), and held tickets (`attent`).
- `PromoCasseRepository.cs`: Damaged/promotional stock adjustments (`procas`).
- `ProductHistoryRepository.cs`: Purchase price change log (`prodhis`/`VPHis`) and creation/modification audit (`hisprod`).
- `TruckLoadingRepository.cs`: Truck loading (`facturec`, `charge`), route sales/returns (`tvent`, `retour`, `camser`), and ledger postings (`ccredit`, `caisse`).
- `CashRegisterRepository.cs`: Cash register inflows/outflows (`caisse`) with per-terminal (`ncaisse`) filtering and station balance aggregation.
- `ExpenseRepository.cs`: Variable expenses (`frais`) and fixed overhead charges (`recup`).
- `StatisticsRepository.cs`: Period revenue/profit/TVA/credit KPIs, product statistics, and consolidated credit overview queries.
- `TableRepository.cs`: POS table management on `[tabl]`.
- `LicenseRepository.cs`: Persistence of ECDSA activation keys (`activation`, `.lic`) and trial window (`trial`).
- `UserPermissionsRepository.cs`: Centralized SQL Server storage (`[dbo].[user_permissions]`) for per-user module, delete, and cost/profit permissions shared across LAN POS stations.
