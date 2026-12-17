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

## Serveur MCP pour Agents IA (`agy` / Claude Desktop / Cursor)

Le projet intègre un serveur **Model Context Protocol (MCP `stdio` JSON-RPC 2.0)** dans `McpServer\GStockSW4.McpServer` relié en temps réel à l'interface `GStockSW4` via un bridge local (`NamedPipe`). Il expose 33 outils permettant à un agent IA de lancer le logiciel, se connecter, naviguer dans les 27 pages, ouvrir/inspecter/remplir/cliquer les 64 fenêtres, capturer des écrans, et exécuter toutes les opérations commerciales et comptables (produits, clients, fournisseurs, factures, achats, comptoir POS, caisse, statistiques, aperçus).

Pour afficher la configuration JSON exacte pour votre poste (ou l'enregistrer sur demande dans Claude / Antigravity) :
```powershell
powershell -ExecutionPolicy Bypass -File .\McpServer\configure-mcp-clients.ps1
```
Exemple d'entrée MCP (`McpServer\mcp-config.example.json`) :
```json
{
  "mcpServers": {
    "gstock-sw4": {
      "command": "C:\\Users\\moham\\Desktop\\GStockSW4\\McpServer\\GStockSW4.McpServer\\bin\\Release\\net10.0-windows\\GStockSW4.McpServer.exe",
      "args": []
    }
  }
}
```
Vérification automatisée de bout en bout du serveur MCP + bridge UI :
```powershell
dotnet build .\McpServer\GStockSW4.McpServer\GStockSW4.McpServer.csproj -c Release
.\McpServer\GStockSW4.McpServer\bin\Release\net10.0-windows\GStockSW4.McpServer.exe --verify-mcp
```

## Structure du projet

- `GStockSW4.sln` / `GStockSW4.csproj`: .NET 10 WinForms solution and project (`Microsoft.Data.SqlClient`, `Dapper`).
- `Program.cs`: Application entry point supporting `--verify-layer1`..`--verify-layer5`, `--verify-license`, `--verify-network`, `--verify-ui`, and `--capture-screens`.
- `Assets/`: App icon (`gstock.ico`), extracted UI images, bundled TTF fonts, and public ECDSA P-256 verification key (`license_public.pem`).
- `Hardware/`: Bundled Aclas weighing-scale SDK (`AclasSDK.dll`, `AclasSDK.ini`).
- `SQL/`: Bundled SQL Server initialization & migration scripts (`gstock.sql`..`gstockviews.sql`) used for fresh Server provisioning.
- `Controls/`: Custom WinForms controls matching Delphi VCL/TMS components.
- `Models/`: POCO models mapped to SQL Server `gstock` tables across all layers & licensing (`LicenseInfo`).
- `Data/`: Dapper/SqlClient repositories across all 5 layers plus `LicenseRepository`.
- `Services/`: `NavigationService`, `DatabaseSettings` (DPAPI LAN network config), `LanDiscoveryService` (UDP beacon & scanner), `SessionService`, `BarcodeRenderer`, `PrintService`, `HardwareIdService`, `LicenseCrypto`, and `LicenseService`.
- `Views/`: Shell (`MainForm`), 27 modular `UserControl` pages, and 64 secondary forms & dialogs (including `NetworkConfigForm` and `ActivationForm`).
- `Installer/`: Smart single-file installer source (`GStockSW4.Setup`) and one-command build script (`build-installer.ps1`).
- `McpServer/`: Standard MCP `stdio` server (`GStockSW4.McpServer`), client setup helpers (`mcp-config.example.json`, `configure-mcp-clients.ps1`) for external AI agents.
