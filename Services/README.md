# Services Directory

Application services and configuration for navigation, database settings, and user session management:

- `INavigationService.cs`: Interface for page navigation and modal form launching.
- `NavigationService.cs`: Singleton navigation service connecting Ribbon actions, pages, and secondary forms.
- `DatabaseSettings.cs`: SQL Server connection string configuration (`.\SQLEXPRESS`, `%AppData%\GStockSW4\server.cfg`, or `GSTOCK_CONNECTION_STRING` env var).
- `SessionService.cs`: Singleton session state managing SQL connectivity, authenticated `Account`, `CompanyInfo`, `AppSettings`, and audit log events.
