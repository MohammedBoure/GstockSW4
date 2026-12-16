# GStockSW4

C# (.NET 10 WinForms) UI and SQL Server backend reconstruction of `GStock.exe` — all 5 architectural layers, ECDSA P-256 hardware-bound licensing, continuous LAN Client-Server network mode, and a self-contained smart installer (`GStockSW4_Setup.exe`).

## Création de l'installeur (`GStockSW4_Setup.exe`)

Exécutez cette commande unique depuis la racine du projet (`C:\Users\moham\Desktop\GStockSW4`) pour compiler l'application, empaqueter les fichiers + scripts SQL + icône, et générer l'installeur autonome complet dans `dist\GStockSW4_Setup.exe` :

```powershell
powershell -ExecutionPolicy Bypass -File .\Installer\build-installer.ps1
```

L'installeur généré (`dist\GStockSW4_Setup.exe`) inclut :
- **Détection automatique intelligente** (installation existante → *Mise à jour / Réparation* / *Reconfigurer Réseau* / *Désinstaller*, détection SQL Server local, et découverte automatique des serveurs `GStock` sur le réseau LAN).
- **Mode Poste Serveur** (initialisation automatique de la base `[gstock]` depuis `SQL/*.sql` si absente, ouverture TCP/IP 1433, SQL Browser 1434, pare-feu Windows et création du compte SQL réseau).
- **Mode Poste Client Réseau** (sélection en 1 clic du serveur détecté sur le LAN + test de connexion + fonctionnement continu).
- **Icône officielle `GStock`** et **fenêtre de chargement identique à l'application** pendant l'installation.

## Structure du projet

- `GStockSW4.sln` / `GStockSW4.csproj`: .NET 10 WinForms solution and project (`Microsoft.Data.SqlClient`, `Dapper`).
- `Program.cs`: Application entry point supporting `--verify-layer1`..`--verify-layer5`, `--verify-license`, `--verify-network`, `--verify-ui`, and `--capture-screens`.
- `Assets/`: App icon (`gstock.ico`), extracted UI images, bundled TTF fonts, and public ECDSA P-256 verification key (`license_public.pem`).
- `SQL/`: Bundled SQL Server initialization & migration scripts (`gstock.sql`..`gstockviews.sql`) used for fresh Server provisioning.
- `Controls/`: Custom WinForms controls matching Delphi VCL/TMS components.
- `Models/`: POCO models mapped to SQL Server `gstock` tables across all layers & licensing (`LicenseInfo`).
- `Data/`: Dapper/SqlClient repositories across all 5 layers plus `LicenseRepository`.
- `Services/`: `NavigationService`, `DatabaseSettings` (DPAPI LAN network config), `LanDiscoveryService` (UDP beacon & scanner), `SessionService`, `BarcodeRenderer`, `PrintService`, `HardwareIdService`, `LicenseCrypto`, and `LicenseService`.
- `Views/`: Shell (`MainForm`), 27 modular `UserControl` pages, and 64 secondary forms & dialogs (including `NetworkConfigForm` and `ActivationForm`).
- `Installer/`: Smart single-file installer source (`GStockSW4.Setup`) and one-command build script (`build-installer.ps1`).
