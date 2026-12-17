using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Services.Hardware;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageAjouterCommande : UserControl
{
    private readonly ProductRepository _prodRepo = new();
    private readonly ClientRepository _clientRepo = new();
    private readonly SalesRepository _salesRepo = new();
    private readonly BindingList<SaleLine> _cart = [];

    private Product? _selectedStockProduct;
    private Client? _selectedClient;
    private decimal _clientOldCredit;
    private string _docType = "bon";
    private bool _syncing;

    public PageAjouterCommande()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid1.AutoGenerateColumns = false;
        DBGrid4.AutoGenerateColumns = false;
        DBGrid4.Enabled = true;
        DBGrid4.DataSource = _cart;
        foreach (DataGridViewColumn col in DBGrid1.Columns)
            if (string.IsNullOrWhiteSpace(col.HeaderText)) col.Visible = false;
        foreach (DataGridViewColumn col in DBGrid4.Columns)
            if (string.IsNullOrWhiteSpace(col.HeaderText)) col.Visible = false;

        // Hide floating add/edit overlays and dock SplitView1 cleanly to Left of p2
        SplitView1.Dock = DockStyle.Left;
        p100.Dock = DockStyle.Left;
        p2.BringToFront();
        RzPanel1.Visible = false;
        Panel1.Visible = false;
        p4.Resize += (_, _) => LayoutGridsSideBySide();
        LayoutGridsSideBySide();

        rmscheck.Text = "Remise";
        tvacheck.Text = "TVA";
        tmbcheck.Text = "Timbre";

        LUCombo8.Items.Clear();
        LUCombo8.Items.AddRange(["bon", "Facture", "Proforma", "Avoire"]);
        LUCombo8.Text = "bon";

        RzComboBox1.Items.Clear();
        RzComboBox1.Items.AddRange(["Espèce", "Chèque", "Virement", "À terme"]);
        RzComboBox1.Text = "Espèce";

        Load += async (_, _) => await InitializePageAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshStockAndRefAsync();
        };

        AdvLUEdit159.TextChanged += async (_, _) => await RefreshStockAsync();
        AdvLUEdit159.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await ScanBarcodeIntoCartAsync(AdvLUEdit159.Text);
                AdvLUEdit159.Text = string.Empty;
                AdvLUEdit159.Focus();
            }
        };
        Edit38.TextChanged += async (_, _) => await RefreshStockAsync();
        AdvLUEdit72.TextChanged += async (_, _) => await RefreshStockAsync();

        DBGrid1.SelectionChanged += (_, _) => LoadSelectedStockProduct();
        DBGrid1.DoubleClick += (_, _) => AddSelectedProductToCart();
        DBGrid4.SelectionChanged += (_, _) => LoadSelectedCartLine();

        bon.Click += async (_, _) => await SetDocTypeAsync("bon");
        com.Click += async (_, _) => await SetDocTypeAsync("Facture");
        pre.Click += async (_, _) => await SetDocTypeAsync("Proforma");
        avo.Click += async (_, _) => await SetDocTypeAsync("Avoire");
        LUCombo8.SelectedIndexChanged += async (_, _) => await SetDocTypeAsync(LUCombo8.Text);

        AdvMetroButton14.Click += async (_, _) => await PickClientAsync();
        AdvMetroButton55.Click += async (_, _) => await LoadClientAsync("0001");

        AdvGlowButton4.Click += (_, _) => { if (_selectedStockProduct != null) Edit92.Text = _selectedStockProduct.Pu.ToString("0.00", CultureInfo.InvariantCulture); };
        AdvGlowButton5.Click += (_, _) => { if (_selectedStockProduct != null) Edit92.Text = _selectedStockProduct.Pch.ToString("0.00", CultureInfo.InvariantCulture); };
        AdvGlowButton134.Click += (_, _) => { if (_selectedStockProduct != null) Edit92.Text = _selectedStockProduct.Ps.ToString("0.00", CultureInfo.InvariantCulture); };
        AdvGlowButton135.Click += (_, _) => { if (_selectedStockProduct != null) Edit92.Text = _selectedStockProduct.Ptv.ToString("0.00", CultureInfo.InvariantCulture); };

        BitBtn27.Click += (_, _) => AddSelectedProductToCart();
        preb.Click += (_, _) => AddSelectedProductToCart();
        avob.Click += (_, _) => AddSelectedProductToCart();
        AdvMetroButton1.Click += async (_, _) => await QuickEditSelectedStockAsync();

        BitBtn2.Click += (_, _) => UpdateSelectedCartLine();
        AdvGlowButton65.Click += (_, _) => RemoveSelectedCartLine();

        rmscheck.CheckedChanged += (_, _) => RecalculateTotals();
        tvacheck.CheckedChanged += (_, _) => RecalculateTotals();
        tmbcheck.CheckedChanged += (_, _) => RecalculateTotals();
        Edit49.TextChanged += (_, _) => { if (!_syncing) RecalculateTotals(keepManualFields: true); };
        Edit48.TextChanged += (_, _) => { if (!_syncing) RecalculateTotals(keepManualFields: true); };
        AdvLUEdit191.TextChanged += (_, _) => { if (!_syncing) RecalculateTotals(keepManualFields: true); };
        Edit22.TextChanged += (_, _) => { if (!_syncing) UpdateClientNewBalance(); };
        ToggleSwitch4.CheckedChanged += (_, _) =>
        {
            if (ToggleSwitch4.Checked)
                Edit22.Text = Edit21.Text;
            else
                Edit22.Text = "0.00";
        };
        AdvMetroButton15.Click += (_, _) => OpenTvaRemiseDialog();

        BitBtn3.Click += async (_, _) => await SaveSaleAsync();
        BitBtn11.Click += (_, _) => ClearCart();
        BitBtn49.Click += async (_, _) =>
        {
            ClearCart();
            await RefreshStockAndRefAsync();
        };
    }

    private async Task InitializePageAsync()
    {
        DateTimePicker1.Value = DateTime.Today;
        await LoadClientAsync("0001");
        await RefreshStockAndRefAsync();
    }

    private async Task RefreshStockAndRefAsync()
    {
        await RefreshStockAsync();
        try
        {
            var nextRef = await DocumentNumberService.PreviewNextSaleRefAsync(_docType);
            Edit6.Text = nextRef;
            Edit59.Text = nextRef;
        }
        catch { }
    }

    private async Task RefreshStockAsync()
    {
        try
        {
            var query = !string.IsNullOrWhiteSpace(AdvLUEdit159.Text) ? AdvLUEdit159.Text
                      : !string.IsNullOrWhiteSpace(Edit38.Text) ? Edit38.Text
                      : AdvLUEdit72.Text;
            var rows = await _prodRepo.GetAllAsync(query);
            DBGrid1.DataSource = rows.ToList();
        }
        catch { }
    }

    private async Task SetDocTypeAsync(string typ)
    {
        _docType = string.IsNullOrWhiteSpace(typ) ? "bon" : typ.Trim();
        LUCombo8.Text = _docType;
        await RefreshStockAndRefAsync();
    }

    private async Task PickClientAsync()
    {
        using var dlg = new ClientSearchForm();
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.SelectedClient != null)
        {
            await ApplyClientAsync(dlg.SelectedClient);
        }
    }

    private async Task LoadClientAsync(string nclient)
    {
        try
        {
            var c = await _clientRepo.GetByCodeAsync(nclient) ?? new Client { Nclient = nclient, Raison = "CLIENTCOMPTOIR" };
            await ApplyClientAsync(c);
        }
        catch { }
    }

    private async Task ApplyClientAsync(Client client)
    {
        _selectedClient = client;
        Edit1.Text = client.Nclient;
        Edit2.Text = client.Raison;
        try
        {
            var bal = await _clientRepo.GetBalanceSummaryAsync(client.Nclient);
            _clientOldCredit = bal.Credit;
            AdvLUEdit168.Text = _clientOldCredit.ToString("0.00", CultureInfo.InvariantCulture);
            UpdateClientNewBalance();
        }
        catch { }
    }

    private void LoadSelectedStockProduct()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is not Product p) return;
        _selectedStockProduct = p;
        desilab.Text = p.Desi;
        Edit93.Text = "1";
        Edit138.Text = "0";
        Edit137.Text = p.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        Edit92.Text = (p.Pu > 0 ? p.Pu : p.Pch).ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit24.Text = "0.00";
    }

    private async Task QuickEditSelectedStockAsync()
    {
        if (_selectedStockProduct == null) return;
        using var dlg = new ProductPriceQtyEditForm();
        dlg.LoadProduct(_selectedStockProduct);
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
        {
            await RefreshStockAsync();
        }
    }

    private void AddSelectedProductToCart()
    {
        if (_selectedStockProduct == null) return;

        var qv = ParseDbl(Edit93.Text, 1);
        var uv = ParseDbl(Edit138.Text);
        var pv = ParseDec(Edit92.Text);
        var pa = ParseDec(Edit137.Text);
        var rem = ParseDbl(AdvLUEdit24.Text);
        var qu = _selectedStockProduct.Qu > 0 ? _selectedStockProduct.Qu : (short)1;

        var amount = StockHelper.ComputeLineAmount(pv, qv, uv, qu, rem);
        var effQty = StockHelper.EffectiveQty(qv, uv, qu);
        var profit = Math.Round((pv - pa) * effQty, 2);

        _cart.Add(new SaleLine
        {
            Nbr = (short)(_cart.Count + 1),
            Idref = _selectedStockProduct.Idref,
            Nomp = _selectedStockProduct.Desi,
            Pv = pv,
            Pa = pa,
            Qv = qv,
            Uv = uv,
            Mt = (double)amount,
            Mont = amount,
            Profi = profit,
            Rmsc = rem,
            Pv1 = _selectedStockProduct.Pu,
            Pv2 = _selectedStockProduct.Pch,
            Unim = _selectedStockProduct.Mesu,
            Typ = _docType,
            Dat = DateTimePicker1.Value.Date
        });

        ReindexCart();
        RecalculateTotals();
    }

    private void LoadSelectedCartLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not SaleLine line) return;
        desilab2.Text = line.Nomp;
        Edit8.Text = line.Qv.ToString("0.##", CultureInfo.InvariantCulture);
        Edit139.Text = line.Uv.ToString("0.##", CultureInfo.InvariantCulture);
        Edit77.Text = line.Pv.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit59.Text = line.Rmsc.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void UpdateSelectedCartLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not SaleLine line) return;
        line.Qv = ParseDbl(Edit8.Text, 1);
        line.Uv = ParseDbl(Edit139.Text);
        line.Pv = ParseDec(Edit77.Text);
        line.Rmsc = ParseDbl(AdvLUEdit59.Text);

        var amount = StockHelper.ComputeLineAmount(line.Pv, line.Qv, line.Uv, 1, line.Rmsc);
        line.Mont = amount;
        line.Mt = (double)amount;
        line.Profi = Math.Round((line.Pv - line.Pa) * (decimal)(line.Qv + line.Uv), 2);

        DBGrid4.Refresh();
        RecalculateTotals();
    }

    private void RemoveSelectedCartLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not SaleLine line) return;
        _cart.Remove(line);
        ReindexCart();
        RecalculateTotals();
    }

    private void ReindexCart()
    {
        short i = 1;
        foreach (var l in _cart) l.Nbr = i++;
    }

    private void OpenTvaRemiseDialog()
    {
        using var dlg = new TvaRemiseDialogForm
        {
            TvaPercent = SessionService.Instance.Settings.Tva,
            RemisePercent = 0
        };
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK)
        {
            var ht = ParseDec(Edit72.Text);
            _syncing = true;
            rmscheck.Checked = dlg.RemisePercent > 0;
            Edit49.Text = Math.Round(ht * (decimal)(dlg.RemisePercent / 100.0), 2).ToString("0.00", CultureInfo.InvariantCulture);
            tvacheck.Checked = dlg.TvaPercent > 0;
            var net = Math.Max(0m, ht - ParseDec(Edit49.Text));
            Edit48.Text = Math.Round(net * (decimal)(dlg.TvaPercent / 100.0), 2).ToString("0.00", CultureInfo.InvariantCulture);
            _syncing = false;
            RecalculateTotals(keepManualFields: true);
        }
    }

    private void RecalculateTotals(bool keepManualFields = false)
    {
        _syncing = true;
        var ht = _cart.Sum(x => x.Mont);
        Edit72.Text = ht.ToString("0.00", CultureInfo.InvariantCulture);

        decimal rms = rmscheck.Checked ? ParseDec(Edit49.Text) : 0m;
        if (!rmscheck.Checked) Edit49.Text = "0.00";
        var afterRms = Math.Max(0m, ht - rms);

        decimal tva;
        if (tvacheck.Checked)
        {
            if (!keepManualFields || ParseDec(Edit48.Text) == 0m)
            {
                var pct = SessionService.Instance.Settings.Tva;
                tva = Math.Round(afterRms * (decimal)(pct / 100.0), 2);
                Edit48.Text = tva.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                tva = ParseDec(Edit48.Text);
            }
        }
        else
        {
            tva = 0m;
            Edit48.Text = "0.00";
        }

        decimal timbre = 0m;
        if (tmbcheck.Checked)
        {
            if (!keepManualFields || ParseDec(AdvLUEdit191.Text) == 0m)
            {
                timbre = Math.Round((afterRms + tva) * 0.01m, 2);
                AdvLUEdit191.Text = timbre.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                timbre = ParseDec(AdvLUEdit191.Text);
            }
        }
        else
        {
            AdvLUEdit191.Text = "0.00";
        }

        var ttc = Math.Round(afterRms + tva + timbre, 2);
        Edit21.Text = ttc.ToString("0.00", CultureInfo.InvariantCulture);
        if (ToggleSwitch4.Checked)
            Edit22.Text = Edit21.Text;
        _syncing = false;

        UpdateClientNewBalance();
    }

    private void UpdateClientNewBalance()
    {
        var ttc = ParseDec(Edit21.Text);
        var vers = ParseDec(Edit22.Text);
        var newBal = _docType.Equals("Proforma", StringComparison.OrdinalIgnoreCase)
            ? _clientOldCredit
            : _docType.Equals("Avoire", StringComparison.OrdinalIgnoreCase)
                ? _clientOldCredit - ttc
                : _clientOldCredit + (ttc - vers);
        AdvLUEdit169.Text = newBal.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async Task SaveSaleAsync()
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Veuillez ajouter au moins un produit au panier.", "Vente", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nclient = string.IsNullOrWhiteSpace(Edit1.Text) ? "0001" : Edit1.Text.Trim();
        var doc = new SaleDocument
        {
            DateF = DateTimePicker1.Value.Date,
            Nclient = nclient,
            Raison = _selectedClient?.Raison ?? Edit2.Text.Trim(),
            Typ = _docType,
            Typ2 = "Détail",
            Paie = string.IsNullOrWhiteSpace(RzComboBox1.Text) ? "Espèce" : RzComboBox1.Text.Trim(),
            Rms = rmscheck.Checked ? ParseDec(Edit49.Text) : 0m,
            Tvan = tvacheck.Checked ? SessionService.Instance.Settings.Tva : 0,
            Tva = tvacheck.Checked ? ParseDec(Edit48.Text) : 0m,
            Tmbn = tmbcheck.Checked ? 1 : 0,
            Tmbr = tmbcheck.Checked ? ParseDec(AdvLUEdit191.Text) : 0m,
            Vers = ParseDec(Edit22.Text)
        };

        var cartCopy = _cart.ToList();
        var created = await _salesRepo.CreateAsync(doc, cartCopy, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage($"Document {created.Typ} N° {created.Ref} enregistré.", FindForm());
        if (QuestionMessageForm.Ask($"Voulez-vous imprimer / prévisualiser {created.Typ} N° {created.Ref} ?", FindForm()) == DialogResult.Yes)
        {
            PrintService.PrintSaleDocument(created, cartCopy, owner: FindForm());
        }

        ClearCart();
        await LoadClientAsync(nclient);
        await RefreshStockAndRefAsync();
    }

    private void LayoutGridsSideBySide()
    {
        if (p4.Width < 200 || p4.Height < 120) return;
        int halfW = (p4.Width - 10) / 2;
        int gridH = Math.Max(100, p4.Height - 78);
        DBGrid1.Location = new Point(2, 24);
        DBGrid1.Size = new Size(halfW, gridH);
        DBGrid4.Location = new Point(halfW + 6, 24);
        DBGrid4.Size = new Size(p4.Width - halfW - 8, gridH);
        DBGrid1.BringToFront();
        DBGrid4.BringToFront();
    }

    private async Task ScanBarcodeIntoCartAsync(string rawCode)
    {
        var clean = (rawCode ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(clean)) return;

        double scannedQty = 1;
        decimal? overridePrice = null;
        Product? prod = await _prodRepo.GetByBarcodeAsync(clean) ?? await _prodRepo.GetByRefAsync(clean);

        if (prod == null && ScaleBarcodeParser.TryParse(clean, null, out var scaleRes))
        {
            prod = await _prodRepo.GetByRefAsync(scaleRes.PluTrimmed)
                ?? await _prodRepo.GetByRefAsync(scaleRes.PluPadded5)
                ?? await _prodRepo.GetByBarcodeAsync(scaleRes.PluPadded5);
            if (scaleRes.WeightKg.HasValue && scaleRes.WeightKg.Value > 0)
                scannedQty = scaleRes.WeightKg.Value;
            else if (scaleRes.EncodedPrice.HasValue)
                overridePrice = scaleRes.EncodedPrice.Value;
        }

        if (prod == null) return;
        _selectedStockProduct = prod;
        decimal pv = overridePrice ?? (prod.Pch > 0 ? prod.Pch : prod.Pu);
        short qu = prod.Qu > 0 ? prod.Qu : (short)1;
        decimal amount = overridePrice.HasValue
            ? overridePrice.Value
            : StockHelper.ComputeLineAmount(pv, scannedQty, 0, qu, 0);
        decimal profit = Math.Round((pv - prod.Pa) * StockHelper.EffectiveQty(scannedQty, 0, qu), 2);

        _cart.Add(new SaleLine
        {
            Nbr = (short)(_cart.Count + 1),
            Idref = prod.Idref,
            Nomp = prod.Desi,
            Pv = pv,
            Pa = prod.Pa,
            Qv = scannedQty,
            Uv = 0,
            Mt = (double)amount,
            Mont = amount,
            Profi = profit,
            Pv1 = prod.Pu,
            Pv2 = prod.Pch,
            Unim = prod.Mesu,
            Typ = _docType,
            Dat = DateTimePicker1.Value.Date
        });
        ReindexCart();
        RecalculateTotals();
    }

    private void ClearCart()
    {
        _cart.Clear();
        desilab2.Text = "------";
        ToggleSwitch4.Checked = false;
        Edit22.Text = "0.00";
        RecalculateTotals();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
