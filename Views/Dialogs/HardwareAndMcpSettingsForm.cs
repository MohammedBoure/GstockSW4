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

    private readonly ComboBox _cmbDocPrinter;
    private readonly ComboBox _cmbPosPrinter;
    private readonly ComboBox _cmbPosPaper;
    private readonly CheckBox _chkPosAutoPrint;
    private readonly CheckBox _chkPosEscPos;
    private readonly ComboBox _cmbBarcodePrinter;
    private readonly ComboBox _cmbBarcodeSymbology;
    private readonly CheckBox _chkDrawerEnabled;
    private readonly CheckBox _chkDrawerAutoOpen;
    private readonly ComboBox _cmbDrawerPrinter;
    private readonly Label _lblHardwareTestStatus;

    private readonly ComboBox _cmbScaleMode;
    private readonly TextBox _txtScaleIp;
    private readonly ComboBox _cmbScaleCom;
    private readonly TextBox _txtWeightPrefixes;
    private readonly TextBox _txtPricePrefixes;
    private readonly TextBox _txtScaleTestCode;
    private readonly Label _lblScaleTestResult;
    private readonly Label _lblAclasStatus;
    private readonly CheckBox _chkPoleEnabled;
    private readonly ComboBox _cmbPoleCom;

    private readonly Label _lblBridgeStatus;
    private readonly TextBox _txtMcpJson;

    public HardwareAndMcpSettingsForm()
    {
        _settings = HardwareSettings.Load();

        Text = "Matériel POS, Imprimantes, Balance & Serveur MCP — GStockSW4";
        ClientSize = new Size(700, 520);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        BackColor = Color.FromArgb(245, 248, 252);
        Font = UiFontStore.GetFont("Segoe UI", 9.5f);

        var ico = UiImageStore.GetAppIcon();
        if (ico != null) Icon = ico;

        var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Color.FromArgb(30, 92, 148) };
        header.Controls.Add(new Label
        {
            Dock = DockStyle.Fill,
            ForeColor = Color.White,
            Font = UiFontStore.GetFont("Segoe UI", 12f, FontStyle.Bold),
            Text = "   Configuration Matériel POS & Serveur MCP (Agents IA)",
            TextAlign = ContentAlignment.MiddleLeft,
            UseMnemonic = false
        });
        Controls.Add(header);

        var tabs = new TabControl
        {
            Location = new Point(12, 62),
            Size = new Size(676, 404),
            Font = UiFontStore.GetFont("Segoe UI", 9.5f)
        };

        var printers = RawPrinterService.GetInstalledPrinters().ToArray();
        var comPorts = SerialHardwareService.ListComPorts().ToArray();

        // Tab 1: Imprimantes & Tiroir
        var tabPrint = new TabPage("Imprimantes & Tiroir-Caisse") { BackColor = Color.White, Padding = new Padding(12) };

        _cmbDocPrinter = AddPrinterRow(tabPrint, "Imprimante Documents (A4/A5) :", 18, printers, _settings.DocumentPrinterName);
        _cmbPosPrinter = AddPrinterRow(tabPrint, "Imprimante Tickets Comptoir :", 54, printers, _settings.PosPrinterName);

        tabPrint.Controls.Add(new Label { Text = "Largeur Ticket :", Location = new Point(16, 92), Size = new Size(120, 22) });
        _cmbPosPaper = new ComboBox { Location = new Point(235, 89), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbPosPaper.Items.AddRange(["80 mm", "58 mm"]);
        _cmbPosPaper.SelectedIndex = _settings.PosPaperWidthMm == 58 ? 1 : 0;
        tabPrint.Controls.Add(_cmbPosPaper);

        _chkPosAutoPrint = new CheckBox { Text = "Imprimer automatiquement après validation POS", Location = new Point(16, 124), Size = new Size(340, 24), Checked = _settings.PosAutoPrintOnSale };
        _chkPosEscPos = new CheckBox { Text = "Mode thermique RAW ESC/POS", Location = new Point(370, 124), Size = new Size(270, 24), Checked = _settings.PosUseRawEscPos };
        tabPrint.Controls.AddRange([_chkPosAutoPrint, _chkPosEscPos]);

        _cmbBarcodePrinter = AddPrinterRow(tabPrint, "Imprimante Étiquettes Code-barres :", 162, printers, _settings.BarcodePrinterName);

        tabPrint.Controls.Add(new Label { Text = "Symbologie par défaut :", Location = new Point(16, 200), Size = new Size(190, 22) });
        _cmbBarcodeSymbology = new ComboBox { Location = new Point(235, 197), Size = new Size(180, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbBarcodeSymbology.Items.AddRange(["Auto", "Ean13", "Code128", "Code39"]);
        _cmbBarcodeSymbology.SelectedItem = _settings.BarcodeDefaultSymbology;
        if (_cmbBarcodeSymbology.SelectedIndex < 0) _cmbBarcodeSymbology.SelectedIndex = 0;
        tabPrint.Controls.Add(_cmbBarcodeSymbology);

        _chkDrawerEnabled = new CheckBox { Text = "Tiroir-caisse activé (RJ11 ESC/POS)", Location = new Point(16, 242), Size = new Size(290, 24), Checked = _settings.CashDrawerEnabled };
        _chkDrawerAutoOpen = new CheckBox { Text = "Ouvrir automatiquement à la validation POS", Location = new Point(320, 242), Size = new Size(330, 24), Checked = _settings.CashDrawerAutoOpenOnPosSale };
        tabPrint.Controls.AddRange([_chkDrawerEnabled, _chkDrawerAutoOpen]);

        _cmbDrawerPrinter = AddPrinterRow(tabPrint, "Imprimante reliée au tiroir :", 276, printers, _settings.CashDrawerPrinterName);

        var btnTestPos = new Button
        {
            Text = "Tester Ticket POS",
            Location = new Point(16, 318),
            Size = new Size(145, 32),
            BackColor = Color.FromArgb(46, 134, 193),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 8.8f, FontStyle.Bold)
        };
        btnTestPos.FlatAppearance.BorderSize = 0;

        var btnTestDrawer = new Button
        {
            Text = "Tester Ouverture Tiroir",
            Location = new Point(168, 318),
            Size = new Size(175, 32),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 8.8f, FontStyle.Bold)
        };
        btnTestDrawer.FlatAppearance.BorderSize = 0;
        _lblHardwareTestStatus = new Label { Location = new Point(350, 318), Size = new Size(305, 34), ForeColor = Color.FromArgb(65, 82, 102) };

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
        tabs.TabPages.Add(tabPrint);

        // Tab 2: Balance & Afficheur Client
        var tabScale = new TabPage("Balance & Afficheur Client") { BackColor = Color.White, Padding = new Padding(12) };
        tabScale.Controls.Add(new Label { Text = "Mode Balance :", Location = new Point(16, 20), Size = new Size(150, 22) });
        _cmbScaleMode = new ComboBox { Location = new Point(175, 17), Size = new Size(200, 25), DropDownStyle = ComboBoxStyle.DropDownList };
        _cmbScaleMode.Items.AddRange(["BarcodeOnly", "AclasSdk", "SerialCom"]);
        _cmbScaleMode.SelectedItem = _settings.ScaleMode;
        if (_cmbScaleMode.SelectedIndex < 0) _cmbScaleMode.SelectedIndex = 0;

        tabScale.Controls.Add(new Label { Text = "IP Balance (Aclas) :", Location = new Point(16, 56), Size = new Size(150, 22) });
        _txtScaleIp = new TextBox { Location = new Point(175, 53), Size = new Size(160, 24), Text = _settings.ScaleIpAddress };

        tabScale.Controls.Add(new Label { Text = "Port COM :", Location = new Point(355, 56), Size = new Size(80, 22) });
        _cmbScaleCom = new ComboBox { Location = new Point(440, 53), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDown };
        _cmbScaleCom.Items.AddRange(comPorts);
        _cmbScaleCom.Text = _settings.ScaleComPort;

        tabScale.Controls.Add(new Label { Text = "Préfixes Poids (EAN-13) :", Location = new Point(16, 92), Size = new Size(160, 22) });
        _txtWeightPrefixes = new TextBox { Location = new Point(175, 89), Size = new Size(120, 24), Text = _settings.ScaleWeightPrefixes };
        tabScale.Controls.Add(new Label { Text = "Préfixes Prix :", Location = new Point(315, 92), Size = new Size(105, 22) });
        _txtPricePrefixes = new TextBox { Location = new Point(425, 89), Size = new Size(135, 24), Text = _settings.ScalePricePrefixes };

        var sdk = AclasScaleService.GetSdkStatus();
        _lblAclasStatus = new Label
        {
            Location = new Point(16, 128),
            Size = new Size(640, 24),
            ForeColor = sdk.DllPresent ? Color.FromArgb(22, 130, 76) : Color.DarkOrange,
            Text = $"SDK Aclas : {sdk.Summary}"
        };

        var btnExportPlu = new Button
        {
            Text = "Exporter Table PLU Aclas (.txt)...",
            Location = new Point(16, 158),
            Size = new Size(240, 30),
            BackColor = Color.FromArgb(232, 242, 252),
            FlatStyle = FlatStyle.Flat
        };
        btnExportPlu.Click += async (_, _) => await ExportAclasPluAsync();

        tabScale.Controls.Add(new Label { Text = "Test Code-barres Balance :", Location = new Point(16, 206), Size = new Size(175, 22) });
        _txtScaleTestCode = new TextBox { Location = new Point(195, 203), Size = new Size(180, 24), Text = "2000012015002" };
        var btnTestScaleCode = new Button { Text = "Analyser", Location = new Point(385, 202), Size = new Size(95, 26), BackColor = Color.FromArgb(30, 92, 148), ForeColor = Color.White, FlatStyle = FlatStyle.Flat };
        btnTestScaleCode.FlatAppearance.BorderSize = 0;
        _lblScaleTestResult = new Label { Location = new Point(16, 236), Size = new Size(640, 26), ForeColor = Color.FromArgb(65, 82, 102) };
        btnTestScaleCode.Click += (_, _) => TestScaleBarcode();

        _chkPoleEnabled = new CheckBox { Text = "Activer afficheur client VFD (Port COM) :", Location = new Point(16, 282), Size = new Size(275, 24), Checked = _settings.PoleDisplayEnabled };
        _cmbPoleCom = new ComboBox { Location = new Point(300, 281), Size = new Size(120, 25), DropDownStyle = ComboBoxStyle.DropDown };
        _cmbPoleCom.Items.AddRange(comPorts);
        _cmbPoleCom.Text = _settings.PoleDisplayComPort;

        tabScale.Controls.AddRange([
            _cmbScaleMode, _txtScaleIp, _cmbScaleCom, _txtWeightPrefixes, _txtPricePrefixes,
            _lblAclasStatus, btnExportPlu, _txtScaleTestCode, btnTestScaleCode, _lblScaleTestResult,
            _chkPoleEnabled, _cmbPoleCom
        ]);
        tabs.TabPages.Add(tabScale);

        // Tab 3: Serveur MCP
        var tabMcp = new TabPage("Serveur MCP (Agents IA)") { BackColor = Color.White, Padding = new Padding(12) };
        bool bridgeUp = AgentBridgeService.Instance.IsRunning;
        _lblBridgeStatus = new Label
        {
            Location = new Point(16, 16),
            Size = new Size(635, 44),
            ForeColor = bridgeUp ? Color.FromArgb(22, 130, 76) : Color.DarkOrange,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold),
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

        _txtMcpJson = new TextBox
        {
            Location = new Point(16, 70),
            Size = new Size(636, 236),
            Multiline = true,
            ReadOnly = true,
            ScrollBars = ScrollBars.Vertical,
            Font = new Font("Consolas", 9.5f),
            Text = mcpJson
        };

        var btnCopyMcp = new Button
        {
            Text = "Copier Configuration JSON MCP (agy / Claude / Cursor)",
            Location = new Point(16, 318),
            Size = new Size(390, 34),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };
        btnCopyMcp.FlatAppearance.BorderSize = 0;
        btnCopyMcp.Click += (_, _) =>
        {
            Clipboard.SetText(_txtMcpJson.Text);
            SuccessMessageForm.ShowMessage("Configuration MCP copiée dans le presse-papiers.", this);
        };

        tabMcp.Controls.AddRange([_lblBridgeStatus, _txtMcpJson, btnCopyMcp]);
        tabs.TabPages.Add(tabMcp);

        Controls.Add(tabs);

        var btnSave = new Button
        {
            Text = "Enregistrer",
            Location = new Point(470, 476),
            Size = new Size(115, 32),
            BackColor = Color.FromArgb(22, 130, 76),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 9.5f, FontStyle.Bold)
        };
        btnSave.FlatAppearance.BorderSize = 0;
        btnSave.Click += (_, _) => SaveAndClose();

        var btnClose = new Button
        {
            Text = "Fermer",
            Location = new Point(594, 476),
            Size = new Size(94, 32),
            BackColor = Color.FromArgb(228, 234, 242),
            FlatStyle = FlatStyle.Flat
        };
        btnClose.FlatAppearance.BorderSize = 0;
        btnClose.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };

        Controls.AddRange([btnSave, btnClose]);
        TestScaleBarcode();
    }

    private ComboBox AddPrinterRow(Control parent, string label, int y, string[] printers, string current)
    {
        parent.Controls.Add(new Label { Text = label, Location = new Point(16, y + 3), Size = new Size(215, 22) });
        var cmb = new ComboBox { Location = new Point(235, y), Size = new Size(415, 25), DropDownStyle = ComboBoxStyle.DropDownList };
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
