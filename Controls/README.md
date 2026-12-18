# Controls Directory

Reusable custom WinForms controls matching the Delphi VCL / TMS components used in GStock:

- `UiThemeHelper.cs`: `UiImageStore` (cached PNG/BMP/ICO asset loader), `UiFontStore` (bundled TTF loader), and `GStockDialogTheme` (shared Delphi-style dialog chrome, section headers, bottom-line labels, inputs, and `GlowButton` factories).
- `GradientLabel.cs`: Gradient-filled label (`TGradientLabel`).
- `GlowButton.cs`: Double-buffered image/gradient button (`TAdvGlowButton`, `TAdvMetroButton`, `TAdvShapeButton`, `TBitBtn`).
- `OfficePage.cs` & `OfficePager.cs`: Custom-drawn Ribbon & multi-page container (`TAdvOfficePager`, `TAdvOfficePage`).
- `StyledDataGridView.cs`: Styled `DataGridView` with `DataPropertyName` column bindings (`TDBAdvGrid`, `TDBGrid`).
- `LookupTextBox.cs`: Flat bordered text input (`TAdvLUEdit`, `TDBAdvLUEdit`, `TEdit`).
- `LookupComboBox.cs`: Styled combo box (`TLUCombo`, `TComboBox`).
- `ToggleSwitchControl.cs`: GDI+ pill toggle switch (`TToggleSwitch`).
- `SmoothDatePicker.cs`: Date picker wrapper (`TAdvSmoothDatePicker`, `TDateTimePicker`).
- `PlaceholderControls.cs`: `SplitViewPanel`, `CircularProgressControl`, `ChartPlaceholderControl`, `ReportPreviewPlaceholder`, `TouchKeyboardControl`, `CalculatorControl`.
