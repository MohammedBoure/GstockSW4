using System.Drawing;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;
using GStockSW4.Services.Hardware;

namespace GStockSW4.Views.Dialogs;

/// <summary>
/// Unified Hardware (Printers, ESC/POS, Cash Drawer, Weighing Scales, Pole Display)
/// and AI Agent MCP Server configuration & diagnostics dialog.
/// </summary>
public sealed class HardwareAndMcpSettingsForm : Form
{
    private HardwareSettings _settings;

    private readonly LookupComboBox _cmbDocPrinter;
    private readonly LookupComboBox _cmbPosPrinter;
    private readonly LookupComboBox _cmbPosPaper;
    private readonly NumericUpDown _numTerminalNumber;
    private readonly CheckBox _chkPosAutoPrint;
    private readonly CheckBox _chkPosEscPos;
    private readonly LookupComboBox _cmbBarcodePrinter;
    private readonly LookupComboBox _cmbBarcodeSymbology;
    private readonly CheckBox _chkDrawerEnabled;
    private readonly CheckBox _chkDrawerAutoOpen;
    private readonly LookupComboBox _cmbDrawerPrinter;
    private readonly Label _lblHardwareTestStatus;

    private readonly LookupComboBox _cmbScaleMode;
    private readonly LookupTextBox _txtScaleIp;
    private readonly LookupComboBox _cmbScaleCom;
    private readonly LookupTextBox _txtWeightPrefixes;
    private readonly LookupTextBox _txtPricePrefixes;
    private readonly LookupTextBox _txtScaleTestCode;
    private readonly Label _lblScaleTestResult;
    private readonly Label _lblAclasStatus;
    private readonly CheckBox _chkPoleEnabled;
    private readonly LookupComboBox _cmbPoleCom;

    private readonly Label _lblBridgeStatus;
    private readonly TextBox _txtMcpJson;

    public HardwareAndMcpSettingsForm()
    {
        _settings = HardwareSettings.Load();

        GStockDialogTheme.ApplyDialogChrome(this, "Configuration Matériel POS, Balance & Serveur MCP", 720, 540);

        var pager = new OfficePager
        {
            Location = new Point(12, 44),
            Size = new Size(696, 424),
            ShowTabs = true,
            TabHeight = 32,
            TabFont = UiFontStore.GetFont("Century Gothic", 9.2f, FontStyle.Bold),
            TabBarBackColor = Color.FromArgb(79, 144, 194),
            TabBarBackColorTo = Color.FromArgb(53, 144, 194),
            TabNormalColor = Color.Transparent,
            TabHoverColor = Color.FromArgb(69, 170, 242),
            TabSelectedColor = SystemColors.Control,
            TabTextColor = Color.White,
            TabHoverTextColor = Color.White,
            TabSelectedTextColor = Color.FromArgb(21, 98, 163),
            PageBackColor = SystemColors.Control,
            PageBorderColor = Color.FromArgb(69, 170, 242)
        };

        var printers = RawPrinterService.GetInstalledPrinters().ToArray();
        var comPorts = SerialHardwareService.ListComPorts().ToArray();

        // Tab 1: Imprimantes & Tiroir
        var tabPrint = new OfficePage { PageKey = "tabPrint", PageTitle = "Imprimantes & Tiroir-Caisse", BackColor = SystemColors.Control };

        tabPrint.Controls.Add(GStockDialogTheme.CreateSectionHeader("Imprimantes & Format Ticket", 14, 10, 668));
        _cmbDocPrinter = AddPrinterRow(tabPrint, "Imprimante Documents :", 42, printers, _settings.DocumentPrinterName);
        _cmbPosPrinter = AddPrinterRow(tabPrint, "Imprimante Tickets POS :", 76, printers, _settings.PosPrinterName);

        tabPrint.Controls.Add(GStockDialogTheme.CreateFieldLabel("Largeur Ticket", 14, 110, 210, 26));
        _cmbPosPaper = new LookupComboBox { Location = new Point(232, 110), Size = new Size(130, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold) };
        _cmbPosPaper.Items.AddRange(["80 mm", "58 mm"]);
        _cmbPosPaper.SelectedIndex = _settings.PosPaperWidthMm == 58 ? 1 : 0;
        tabPrint.Controls.Add(_cmbPosPaper);

        tabPrint.Controls.Add(GStockDialogTheme.CreateFieldLabel("N° Caisse (01..99)", 382, 110, 190, 26));
        _numTerminalNumber = new NumericUpDown
        {
            Name = "numTerminalNumber",
            Location = new Point(580, 111),
            Size = new Size(98, 25),
            Minimum = 1,
            Maximum = 99,
            Value = Math.Clamp(_settings.PosTerminalNumber, 1, 99),
            Font = UiFontStore.GetFont("Arial", 9.5f, FontStyle.Bold),
            TextAlign = HorizontalAlignment.Center
        };
        tabPrint.Controls.Add(_numTerminalNumber);

        _chkPosAutoPrint = new CheckBox { Text = "Impression auto après validation POS", Location = new Point(16, 144), Size = new Size(320, 24), Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold), Checked = _settings.PosAutoPrintOnSale };
        _chkPosEscPos = new CheckBox { Text = "Mode thermique RAW ESC/POS", Location = new Point(365, 144), Size = new Size(300, 24), Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold), Checked = _settings.PosUseRawEscPos };
        tabPrint.Controls.AddRange([_chkPosAutoPrint, _chkPosEscPos]);

        _cmbBarcodePrinter = AddPrinterRow(tabPrint, "Imprimante Code-barres :", 176, printers, _settings.BarcodePrinterName);

        tabPrint.Controls.Add(GStockDialogTheme.CreateFieldLabel("Symbologie", 14, 210, 210, 26));
        _cmbBarcodeSymbology = new LookupComboBox { Location = new Point(232, 210), Size = new Size(180, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold) };
        _cmbBarcodeSymbology.Items.AddRange(["Auto", "Ean13", "Code128", "Code39"]);
        _cmbBarcodeSymbology.SelectedItem = _settings.BarcodeDefaultSymbology;
        if (_cmbBarcodeSymbology.SelectedIndex < 0) _cmbBarcodeSymbology.SelectedIndex = 0;
        tabPrint.Controls.Add(_cmbBarcodeSymbology);

        tabPrint.Controls.Add(GStockDialogTheme.CreateSectionHeader("Tiroir-Caisse (RJ11)", 14, 246, 668));
        _chkDrawerEnabled = new CheckBox { Text = "Tiroir-caisse activé (RJ11 ESC/POS)", Location = new Point(16, 274), Size = new Size(300, 24), Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold), Checked = _settings.CashDrawerEnabled };
        _chkDrawerAutoOpen = new CheckBox { Text = "Ouvrir automatiquement à la vente POS", Location = new Point(330, 274), Size = new Size(340, 24), Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold), Checked = _settings.CashDrawerAutoOpenOnPosSale };
        tabPrint.Controls.AddRange([_chkDrawerEnabled, _chkDrawerAutoOpen]);

        _cmbDrawerPrinter = AddPrinterRow(tabPrint, "Imprimante Tiroir :", 304, printers, _settings.CashDrawerPrinterName);

        var btnTestPos = GStockDialogTheme.CreateButton("Tester Ticket POS", 14, 340, 165, 38, GStockButtonTone.Sky, null, "btnTestPos");
        var btnTestDrawer = GStockDialogTheme.CreateButton("Tester Ouverture Tiroir", 186, 340, 185, 38, GStockButtonTone.Sky, null, "btnTestDrawer");
        _lblHardwareTestStatus = new Label
        {
            Location = new Point(378, 340),
            Size = new Size(304, 38),
            BackColor = SystemColors.Control,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = UiFontStore.GetFont("Arial", 8.8f, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleLeft
        };

        btnTestPos.Click += (_, _) =>
        {
            var prn = _cmbPosPrinter.SelectedIndex <= 0 ? null : _cmbPosPrinter.Text;
            var widthMm = _cmbPosPaper.SelectedIndex == 1 ? 58 : 80;
            var sampleDoc = new GStockSW4.Models.PosDocument
            {
                Ref = "TEST-001",
                DateF = DateTime.Today,
                Tim = DateTime.Now.ToString("HH:mm:ss"),
                Raison = "TEST COMPTOIR",
                Mont = 180m,
                Vers = 200m,
                Rest = 0m
            };
            var sampleLines = new List<GStockSW4.Models.PosLine>
            {
                new() { Nbr = 1, Nomp = "TEST ARTICLE 1", Pv = 100m, Qv = 1, Mont = 100m },
                new() { Nbr = 2, Nomp = "TEST ARTICLE 2", Pv = 40m, Qv = 2, Mont = 80m }
            };
            var resolved = RawPrinterService.ResolvePrinterName(prn);
            if (string.IsNullOrWhiteSpace(resolved))
            {
                _lblHardwareTestStatus.ForeColor = Color.Crimson;
                _lblHardwareTestStatus.Text = "Aucune imprimante ticket configurée.";
                return;
            }
            var esc = RawPrinterService.BuildEscPosReceiptBytes(sampleDoc, sampleLines, SessionService.Instance.Company, widthMm, openDrawer: false);
            var (ok, msg) = RawPrinterService.SendRawBytes(resolved, esc, "GStockSW4 Test Ticket");
            _lblHardwareTestStatus.ForeColor = ok ? Color.FromArgb(22, 130, 76) : Color.Crimson;
            _lblHardwareTestStatus.Text = msg;
        };

        btnTestDrawer.Click += (_, _) =>
        {
            var prn = _cmbDrawerPrinter.SelectedIndex <= 0 ? (_cmbPosPrinter.SelectedIndex <= 0 ? null : _cmbPosPrinter.Text) : _cmbDrawerPrinter.Text;
            var (ok, msg) = RawPrinterService.OpenCashDrawer(prn);
            _lblHardwareTestStatus.ForeColor = ok ? Color.FromArgb(22, 130, 76) : Color.Crimson;
            _lblHardwareTestStatus.Text = msg;
        };
        tabPrint.Controls.AddRange([btnTestPos, btnTestDrawer, _lblHardwareTestStatus]);
        pager.AddPage(tabPrint);

        // Tab 2: Balance & Afficheur Client
        var tabScale = new OfficePage { PageKey = "tabScale", PageTitle = "Balance & Afficheur Client", BackColor = SystemColors.Control };

        tabScale.Controls.Add(GStockDialogTheme.CreateSectionHeader("Balance & Codes-barres EAN-13", 14, 10, 668));
        tabScale.Controls.Add(GStockDialogTheme.CreateFieldLabel("Mode Balance", 14, 42, 155, 26));
        _cmbScaleMode = new LookupComboBox { Location = new Point(176, 42), Size = new Size(200, 26), DropDownStyle = ComboBoxStyle.DropDownList, Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold) };
        _cmbScaleMode.Items.AddRange(["BarcodeOnly", "AclasSdk", "SerialCom"]);
        _cmbScaleMode.SelectedItem = _settings.ScaleMode;
        if (_cmbScaleMode.SelectedIndex < 0) _cmbScaleMode.SelectedIndex = 0;

        tabScale.Controls.Add(GStockDialogTheme.CreateFieldLabel("IP Balance (Aclas)", 14, 78, 155, 26));
        _txtScaleIp = GStockDialogTheme.CreateTextBox("txtScaleIp", 176, 78, 175, 26);
        _txtScaleIp.Text = _settings.ScaleIpAddress;

        tabScale.Controls.Add(GStockDialogTheme.CreateFieldLabel("Port COM", 370, 78, 100, 26));
        _cmbScaleCom = new LookupComboBox { Location = new Point(478, 78), Size = new Size(130, 26), DropDownStyle = ComboBoxStyle.DropDown, Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold) };
        _cmbScaleCom.Items.AddRange(comPorts);
        _cmbScaleCom.Text = _settings.ScaleComPort;

        tabScale.Controls.Add(GStockDialogTheme.CreateFieldLabel("Préfixes Poids", 14, 114, 155, 26));
        _txtWeightPrefixes = GStockDialogTheme.CreateTextBox("txtWeightPrefixes", 176, 114, 150, 26);
        _txtWeightPrefixes.Text = _settings.ScaleWeightPrefixes;

        tabScale.Controls.Add(GStockDialogTheme.CreateFieldLabel("Préfixes Prix", 340, 114, 130, 26));
        _txtPricePrefixes = GStockDialogTheme.CreateTextBox("txtPricePrefixes", 478, 114, 130, 26);
        _txtPricePrefixes.Text = _settings.ScalePricePrefixes;

        var sdk = AclasScaleService.GetSdkStatus();
        _lblAclasStatus = new Label
        {
            Location = new Point(14, 150),
            Size = new Size(668, 22),
            BackColor = SystemColors.Control,
            ForeColor = sdk.DllPresent ? Color.FromArgb(22, 130, 76) : Color.DarkOrange,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold),
            Text = $"SDK Aclas : {sdk.Summary}"
        };

        var btnExportPlu = GStockDialogTheme.CreateButton("Exporter Table PLU Aclas (.txt)...", 14, 180, 265, 34, GStockButtonTone.Sky);
        btnExportPlu.Click += async (_, _) => await ExportAclasPluAsync();

        tabScale.Controls.Add(GStockDialogTheme.CreateFieldLabel("Test Code Balance", 14, 226, 155, 26));
        _txtScaleTestCode = GStockDialogTheme.CreateTextBox("txtScaleTestCode", 176, 226, 195, 26);
        _txtScaleTestCode.Text = "2000012015002";
        var btnTestScaleCode = GStockDialogTheme.CreateButton("Analyser", 380, 224, 110, 30, GStockButtonTone.PrimaryBlue);
        _lblScaleTestResult = new Label
        {
            Location = new Point(14, 260),
            Size = new Size(668, 24),
            BackColor = SystemColors.Control,
            ForeColor = Color.FromArgb(21, 98, 163),
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold)
        };
        btnTestScaleCode.Click += (_, _) => TestScaleBarcode();

        tabScale.Controls.Add(GStockDialogTheme.CreateSectionHeader("Afficheur Client (VFD)", 14, 294, 668));
        _chkPoleEnabled = new CheckBox
        {
            Text = "Activer afficheur client VFD (Port COM) :",
            Location = new Point(16, 326),
            Size = new Size(295, 24),
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold),
            Checked = _settings.PoleDisplayEnabled
        };
        _cmbPoleCom = new LookupComboBox { Location = new Point(320, 325), Size = new Size(135, 26), DropDownStyle = ComboBoxStyle.DropDown, Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold) };
        _cmbPoleCom.Items.AddRange(comPorts);
        _cmbPoleCom.Text = _settings.PoleDisplayComPort;

        tabScale.Controls.AddRange([
            _cmbScaleMode, _txtScaleIp, _cmbScaleCom, _txtWeightPrefixes, _txtPricePrefixes,
            _lblAclasStatus, btnExportPlu, _txtScaleTestCode, btnTestScaleCode, _lblScaleTestResult,
            _chkPoleEnabled, _cmbPoleCom
        ]);
        pager.AddPage(tabScale);

        // Tab 3: Serveur MCP
        var tabMcp = new OfficePage { PageKey = "tabMcp", PageTitle = "Serveur MCP (Agents IA)", BackColor = SystemColors.Control };
        tabMcp.Controls.Add(GStockDialogTheme.CreateSectionHeader("Configuration Bridge & MCP (Agents IA)", 14, 10, 668));

        bool bridgeUp = AgentBridgeService.Instance.IsRunning;
        _lblBridgeStatus = new Label
        {
            Location = new Point(14, 42),
            Size = new Size(668, 42),
            BackColor = SystemColors.Control,
            ForeColor = bridgeUp ? Color.FromArgb(22, 130, 76) : Color.DarkOrange,
            Font = UiFontStore.GetFont("Arial", 9.2f, FontStyle.Bold),
            Text = $"Bridge UI Local : {(bridgeUp ? "Actif" : "Inactif")}\n" +
                   $"Canal Named Pipe : \\\\.\\pipe\\{AgentBridgeService.Instance.ActivePipeName}"
        };

        var mcpExePath = ResolveMcpExePath();
        var mcpJson = JsonSerializer.Serialize(new
        {
            mcpServers = new Dictionary<string, object>
            {
                ["gstock-sw4"] = new { command = mcpExePath, args = Array.Empty<string>() }
            }
        }, new JsonSerializerOptions { WriteIndented = true });

        var (mcpBorder, mcpBox) = GStockDialogTheme.CreateMultilineBox("txtMcpJson", 14, 92, 668, 232, readOnly: true, font: UiFontStore.GetFont("Consolas", 9.3f));
        _txtMcpJson = mcpBox;
        _txtMcpJson.Text = mcpJson;

        var btnCopyMcp = GStockDialogTheme.CreateButton("Copier Configuration JSON MCP (agy / Claude / Cursor)", 14, 336, 410, 40, GStockButtonTone.PrimaryBlue);
        btnCopyMcp.Click += (_, _) =>
        {
            Clipboard.SetText(_txtMcpJson.Text);
            SuccessMessageForm.ShowMessage("Configuration MCP copiée dans le presse-papiers.", this);
        };

        tabMcp.Controls.AddRange([_lblBridgeStatus, mcpBorder, btnCopyMcp]);
        pager.AddPage(tabMcp);
        pager.SelectedIndex = 0;

        Controls.Add(pager);

        var btnSave = GStockDialogTheme.CreateButton("Enregistrer", 440, 478, 135, 48, GStockButtonTone.ConfirmGreen, null, "btnSaveHardware");
        btnSave.Click += (_, _) => SaveAndClose();

        var btnClose = GStockDialogTheme.CreateButton("Fermer", 582, 478, 126, 48, GStockButtonTone.DangerRed, null, "btnCloseHardware");
        btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange([btnSave, btnClose]);
        TestScaleBarcode();
    }

    private LookupComboBox AddPrinterRow(Control parent, string label, int y, string[] printers, string current)
    {
        parent.Controls.Add(GStockDialogTheme.CreateFieldLabel(label, 14, y, 210, 26));
        var cmb = new LookupComboBox
        {
            Location = new Point(232, y),
            Size = new Size(446, 26),
            DropDownStyle = ComboBoxStyle.DropDownList,
            Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold)
        };
        cmb.Items.Add("(Imprimante par défaut Windows)");
        foreach (var p in printers) cmb.Items.Add(p);
        int idx = string.IsNullOrWhiteSpace(current) ? 0 : cmb.Items.IndexOf(current);
        cmb.SelectedIndex = idx >= 0 ? idx : 0;
        parent.Controls.Add(cmb);
        return cmb;
    }

    private void TestScaleBarcode()
    {
        var code = _txtScaleTestCode.Text.Trim();
        var tempCfg = new HardwareSettings
        {
            ScaleWeightPrefixes = _txtWeightPrefixes.Text,
            ScalePricePrefixes = _txtPricePrefixes.Text
        };
        if (ScaleBarcodeParser.TryParse(code, tempCfg, out var res))
        {
            _lblScaleTestResult.ForeColor = Color.FromArgb(22, 130, 76);
            _lblScaleTestResult.Text = res.IsPriceEncoded
                ? $"Valide : PLU={res.PluTrimmed} ({res.PluPadded5}) | Prix encodé = {res.EncodedPrice:0.00} DA"
                : $"Valide : PLU={res.PluTrimmed} ({res.PluPadded5}) | Poids = {res.WeightKg:0.000} kg";
        }
        else
        {
            _lblScaleTestResult.ForeColor = Color.DarkOrange;
            _lblScaleTestResult.Text = "Code non reconnu comme code-barres balance EAN-13 (préfixes 20..29).";
        }
    }

    private async Task ExportAclasPluAsync()
    {
        using var sfd = new SaveFileDialog
        {
            Filter = "Fichier PLU Aclas (*.txt)|*.txt",
            FileName = $"GStock_Aclas_PLU_{DateTime.Today:yyyyMMdd}.txt"
        };
        if (sfd.ShowDialog(this) != DialogResult.OK) return;
        var prods = await new ProductRepository().GetAllAsync();
        AclasScaleService.ExportAclasPluFile(prods, sfd.FileName);
        SuccessMessageForm.ShowMessage($"Table PLU exportée ({prods.Count} produits).", this);
    }

    private void SaveAndClose()
    {
        _settings.DocumentPrinterName = _cmbDocPrinter.SelectedIndex <= 0 ? string.Empty : _cmbDocPrinter.Text;
        _settings.PosPrinterName = _cmbPosPrinter.SelectedIndex <= 0 ? string.Empty : _cmbPosPrinter.Text;
        _settings.PosPaperWidthMm = _cmbPosPaper.SelectedIndex == 1 ? 58 : 80;
        _settings.PosTerminalNumber = (int)_numTerminalNumber.Value;
        _settings.PosAutoPrintOnSale = _chkPosAutoPrint.Checked;
        _settings.PosUseRawEscPos = _chkPosEscPos.Checked;
        _settings.BarcodePrinterName = _cmbBarcodePrinter.SelectedIndex <= 0 ? string.Empty : _cmbBarcodePrinter.Text;
        _settings.BarcodeDefaultSymbology = _cmbBarcodeSymbology.Text;
        _settings.CashDrawerEnabled = _chkDrawerEnabled.Checked;
        _settings.CashDrawerAutoOpenOnPosSale = _chkDrawerAutoOpen.Checked;
        _settings.CashDrawerPrinterName = _cmbDrawerPrinter.SelectedIndex <= 0 ? string.Empty : _cmbDrawerPrinter.Text;
        _settings.ScaleMode = _cmbScaleMode.Text;
        _settings.ScaleIpAddress = _txtScaleIp.Text.Trim();
        _settings.ScaleComPort = _cmbScaleCom.Text.Trim();
        _settings.ScaleWeightPrefixes = _txtWeightPrefixes.Text.Trim();
        _settings.ScalePricePrefixes = _txtPricePrefixes.Text.Trim();
        _settings.PoleDisplayEnabled = _chkPoleEnabled.Checked;
        _settings.PoleDisplayComPort = _cmbPoleCom.Text.Trim();

        HardwareSettings.Save(_settings);
        SuccessMessageForm.ShowMessage("Paramètres matériel enregistrés.", this);
        DialogResult = DialogResult.OK;
        Close();
    }

    private static string ResolveMcpExePath()
    {
        var baseDir = AppContext.BaseDirectory;
        var installed = Path.Combine(baseDir, "McpServer", "GStockSW4.McpServer.exe");
        if (File.Exists(installed)) return installed;
        var dev = Path.GetFullPath(Path.Combine(baseDir, "..", "..", "..", "McpServer", "GStockSW4.McpServer", "bin", "Release", "net10.0-windows", "GStockSW4.McpServer.exe"));
        return File.Exists(dev) ? dev : installed;
    }
}
