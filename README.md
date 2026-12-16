# GStockSW4

C# (.NET 10 WinForms) UI reconstruction of `GStock.exe` ready for SQL Server backend integration.

- `GStockSW4.sln` / `GStockSW4.csproj`: .NET 10 WinForms solution and project.
- `Program.cs`: Application entry point (`--verify-ui` and `--capture-screens` supported).
- `Assets/`: Extracted UI images (417 files, including RGBA transparent PNG conversions) and bundled TTF fonts (34 files).
- `Controls/`: Custom WinForms controls matching Delphi VCL/TMS components.
- `Services/`: Navigation service and SQL Server configuration placeholder.
- `Views/`: Shell (`MainForm`), 27 modular `UserControl` pages, and 61 secondary forms & dialogs.
