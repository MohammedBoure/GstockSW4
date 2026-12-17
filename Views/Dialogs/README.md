# Views/Dialogs Directory

Dialogs, splash screen, network setup, activation, and screen explorer:

- `ScreenExplorerForm.cs`: Interactive F12 launcher for all 27 pages and 61+ forms/dialogs.
- `ModalBackdropForm.cs` / `ModalBackdropForm.Designer.cs`: `Form13` (Delphi `TFORM13`).
- `QuestionMessageForm.cs` / `QuestionMessageForm.Designer.cs`: `QUESMS` (Delphi `TQUESMS`).
- `SplashScreenForm.cs` / `SplashScreenForm.Designer.cs`: `splashscreen` (Delphi `TSPLASHSCREEN`) with G-STOCK logo, codded footer, and progress bar.
- `SuccessMessageForm.cs` / `SuccessMessageForm.Designer.cs`: `Infos - GStock` (Delphi `TSUCCESMS`).
- `ActivationForm.cs`: ECDSA P-256 hardware-bound license activation dialog (`Code Machine` + `GS4-` key entry).
- `NetworkConfigForm.cs`: Interactive LAN Network & SQL Server configuration dialog with automatic server discovery, Serveur/Client role switching, and connection testing.
- `HardwareAndMcpSettingsForm.cs`: 3-tab dialog for POS/document/barcode printers, RJ11 cash drawer, AclasSDK/RS-232 scales, VFD pole display, and AI Agent MCP configuration.
