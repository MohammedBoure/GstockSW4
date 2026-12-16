# Data Directory

SQL Server repository layer using `Microsoft.Data.SqlClient` and `Dapper` against database `gstock`:

- `SqlConnectionFactory.cs`: Creates and tests SQL Server connections using `DatabaseSettings`.
- `AccountRepository.cs`: User authentication, listing, and CRUD on `[account]`.
- `CompanyRepository.cs`: Reads and saves company profile and logo on `[company]`.
- `SettingsRepository.cs`: Reads and saves application settings on `[sett]`.
- `LogRepository.cs`: Reads, searches, inserts, and clears audit logs on `[log]`.
- `DashboardRepository.cs`: Computes live KPI counts and cash balance for `PageHome`.
