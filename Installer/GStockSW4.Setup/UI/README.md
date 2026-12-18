# Installer UI

- `EmbeddedAssetLoader.cs`: Extracts embedded branding assets (`gstock.ico`, `logo.png`, `footer.png`, `close_x.png`) from the installer executable.
- `GStockSetupControls.cs`: Native GStock-themed controls (`SetupGradientLabel`, `SetupGlowButton`, `SetupTextBox`, `SetupSidebarPanel`) matching `GradientLabel`, `GlowButton`, and `LookupTextBox`.
- `SetupSplashProgressForm.cs`: Frameless GStock-branded loading progress window kept for `--verify-installer` compatibility.
- `SetupWizardForm.cs`: Official 6-step installation wizard (Bienvenue, Type & Dossier, SQL & Réseau LAN, Récapitulatif, Progression, Terminé) matching GStockSW4's visual theme.
