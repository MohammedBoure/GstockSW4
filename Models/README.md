# Models Directory

POCO data models mapped directly to SQL Server tables in database `gstock`:

- `Account.cs`: Maps `[account]` table (`ID`, `Typ`, `nom`, `mdp`, `del`).
- `CompanyInfo.cs`: Maps `[company]` table (company identity, fiscal numbers, bank details, and logo bytes).
- `AppSettings.cs`: Maps `[sett]` table (TVA, discount defaults, barcode/image flags, print format).
- `AuditLogEntry.cs`: Maps `[log]` table (operation audit trail).
- `DashboardMetrics.cs`: Aggregated KPI counts and cash register balance for `PageHome`.
- `Product.cs`: Maps `[product]` table with computed `Unc`/`UNC` total unit count.
- `ProductBarcode.cs`: Maps `[pref]` secondary barcode entries.
- `StockValuation.cs`: Total inventory value in purchase, wholesale, and retail prices.
- `Client.cs`: Maps `[client]` table.
- `Supplier.cs`: Maps `[fournisseur]` table.
- `Truck.cs`: Maps `[camion]` table.
- `CreditMovement.cs`: Ledger movement and `BalanceSummary` for `[credit]`, `[fcredit]`, and `[ccredit]`.
