# Installer Directory

Contains the smart self-contained installer source (`GStockSW4.Setup/`) and the one-command build script:

- `build-installer.ps1`: Automates publishing `GStockSW4` (`win-x64`), packaging `Embedded/payload.zip`, compiling `GStockSW4.Setup` as a single self-contained executable (`..\dist\GStockSW4_Setup.exe`), and verifying the generated installer via `--verify-installer`.
- `GStockSW4.Setup/`: .NET 10 WinForms smart installer application.
