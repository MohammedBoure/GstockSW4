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
- `SaleDocument.cs`: Sales document (`facture` + `cal`) and line items (`commande`).
- `PurchaseDocument.cs`: Purchase document (`recu` + `cal`) and line items (`entre`).
- `PosDocument.cs`: POS counter receipt (`bon*`), lines (`comptoir*`), held slips (`attent`), and favorites (`TFav`).
- `PromoCasseEntry.cs`: Defective/promotional stock adjustments (`procas`).
- `ProductHistory.cs`: Purchase price change log (`prodhis`) and product creation/edit audit (`hisprod`).
- `TruckLoading.cs`: Truck loading (`facturec`, `charge`), sold (`tvent`), return (`retour`), and route expenses (`camser`).
- `CashEntry.cs`: Cash register movements (`caisse`).
- `ExpenseEntry.cs`: Variable expenses (`frais`) and fixed overhead charges (`recup`).
- `FinancialSummary.cs`: Aggregated financial KPIs, product statistics, and credit overview rows.
- `TableEntry.cs`: POS table assignments (`tabl`) and customer loyalty cards (`cartf`).
- `LicenseInfo.cs`: `LicenseState` enum and `LicenseStatus` model for runtime licensing evaluation.
