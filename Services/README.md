# Services Directory

Application services and configuration placeholders ready for SQL Server backend integration:

- `INavigationService.cs`: Interface for page navigation and modal form launching.
- `NavigationService.cs`: Singleton navigation service connecting Ribbon actions, pages, and secondary forms.
- `DatabaseSettings.cs`: SQL Server connection string configuration (`Server=.\SQLEXPRESS;Database=gstock;...`, or `GSTOCK_CONNECTION_STRING` env var).
