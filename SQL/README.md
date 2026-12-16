# SQL Directory

Bundled SQL Server initialization and schema migration scripts for database `gstock`. Executed sequentially by the installer (`GStockSW4_Setup.exe`) when provisioning a new `GStock` Server workstation:

1. `gstock.sql`: Core table schema creation for `gstock` (products, clients, suppliers, trucks, invoices, POS, cash register, logs, company, settings, users).
2. `gstockalter.sql`: Column additions, constraints, defaults, and schema upgrades applied on top of `gstock.sql`.
3. `gstockdbalter.sql`: Database compatibility and secondary schema adjustments.
4. `gstockviews.sql`: Analytical and reporting SQL views (`VPHis`, `VMFC`, `V_RecR_Cal`, `V_RecF_Cal`, `V_RecB_Cal`, `V_RecFC_Cal`, `V_RecCamSer_Cal`, etc.).
5. `gstockinsert.sql`: Initial seed records (default `ADMIN` user, default `CLIENTCOMPTOIR`, `idnum` document counters, default settings/company row).
