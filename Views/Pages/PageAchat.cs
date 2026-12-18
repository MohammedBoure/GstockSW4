using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageAchat : UserControl
{
    private readonly ProductRepository _prodRepo = new();
    private readonly SupplierRepository _supRepo = new();
    private readonly PurchaseRepository _purchaseRepo = new();
    private readonly BindingList<PurchaseLine> _cart = [];

    private Product? _selectedProduct;
    private Supplier? _selectedSupplier;
    private decimal _supplierOldCredit;
    private string _docType = "bon";
    private bool _syncing;

    public PageAchat()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        SplitView3.Dock = DockStyle.Left;
        SplitView3.Width = 332;
        p13.BringToFront();

        DBGrid11.AutoGenerateColumns = false;
        DBGrid12.AutoGenerateColumns = false;
        DBGrid12.DataSource = _cart;

        LUCombo18.Items.Clear();
        LUCombo18.Items.AddRange(["bon", "Facture", "CMD"]);
        LUCombo18.Text = "bon";

        Load += async (_, _) => await InitializePageAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshStockAndRefAsync();
        };

        AdvLUEdit180.TextChanged += async (_, _) => await RefreshStockAsync();
        AdvLUEdit180.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                var code = (AdvLUEdit180.Text ?? string.Empty).Trim();
                if (!string.IsNullOrEmpty(code))
                {
                    var prod = await _prodRepo.GetByBarcodeAsync(code) ?? await _prodRepo.GetByRefAsync(code);
                    if (prod != null)
                    {
                        _selectedProduct = prod;
                        Edit95.Text = prod.Idref;
                        AdvLUEdit52.Text = prod.Barcod;
                        Edit96.Text = "1";
                        AdvLUEdit93.Text = "0";
                        Edit97.Text = prod.Pa.ToString("0.00", CultureInfo.InvariantCulture);
                        AdvLUEdit147.Text = prod.Pu.ToString("0.00", CultureInfo.InvariantCulture);
                        AdvLUEdit148.Text = prod.Pch.ToString("0.00", CultureInfo.InvariantCulture);
                        AddLineToCart();
                    }
                    AdvLUEdit180.Text = string.Empty;
                    AdvLUEdit180.Focus();
                }
            }
        };
        AdvLUEdit181.TextChanged += async (_, _) => await RefreshStockAsync();
        Edit91.TextChanged += async (_, _) => await RefreshStockAsync();

        DBGrid11.SelectionChanged += (_, _) => LoadSelectedProduct();
        DBGrid11.DoubleClick += (_, _) => AddLineToCart();
        DBGrid12.SelectionChanged += (_, _) => LoadSelectedCartLine();

        ba.Click += async (_, _) => await SetDocTypeAsync("bon");
        bac.Click += async (_, _) => await SetDocTypeAsync("CMD");
        LUCombo18.SelectedIndexChanged += async (_, _) => await SetDocTypeAsync(LUCombo18.Text);

        AdvMetroButton19.Click += async (_, _) => await PickSupplierAsync();
        AdvMetroButton50.Click += async (_, _) => await LoadSupplierAsync("0001");

        BitBtn22.Click += (_, _) => AddLineToCart();
        AdvGlowButton104.Click += (_, _) => AddLineToCart();
        AdvGlowButton105.Click += (_, _) => UpdateSelectedCartLine();
        BitBtn23.Click += (_, _) => RemoveSelectedCartLine();

        cxCheckBox2.CheckedChanged += (_, _) => RecalculateTotals();
        cxCheckBox1.CheckedChanged += (_, _) => RecalculateTotals();
        cxCheckBox3.CheckedChanged += (_, _) => RecalculateTotals();
        AdvLUEdit165.TextChanged += (_, _) => { if (!_syncing) RecalculateTotals(keepManual: true); };
        AdvLUEdit192.TextChanged += (_, _) => { if (!_syncing) RecalculateTotals(keepManual: true); };
        AdvLUEdit166.TextChanged += (_, _) => { if (!_syncing) RecalculateTotals(keepManual: true); };
        AdvLUEdit1.TextChanged += (_, _) => { if (!_syncing) UpdateSupplierNewBalance(); };
        ToggleSwitch25.CheckedChanged += (_, _) =>
        {
            AdvLUEdit1.Text = ToggleSwitch25.Checked ? AdvLUEdit167.Text : "0.00";
        };
        AdvMetroButton66.Click += (_, _) => OpenTvaRemiseDialog();

        AdvGlowButton1.Click += async (_, _) => await SavePurchaseAsync();
        BitBtn21.Click += async (_, _) => await SavePurchaseAsync();
        AdvGlowButton151.Click += async (_, _) => await SavePurchaseAsync();
        AdvGlowButton84.Click += (_, _) => ClearCart();
        BitBtn20.Click += (_, _) => PrintPreviewCart();
        AdvGlowButton48.Click += (_, _) => PrintPreviewCart();
    }

    private void PrintPreviewCart()
    {
        if (_cart.Count == 0) return;
        var doc = new PurchaseDocument
        {
            Ref = AdvLUEdit139.Text,
            DateR = DateTimePicker12.Value.Date,
            Nfour = Edit81.Text.Trim(),
            Raison = Edit80.Text.Trim(),
            Typ = _docType,
            Mont = ParseDec(Edit90.Text),
            Tva = ParseDec(AdvLUEdit165.Text),
            Rms = ParseDec(AdvLUEdit166.Text),
            Ttc = ParseDec(AdvLUEdit167.Text),
            Vers = ParseDec(AdvLUEdit1.Text)
        };
        doc.Rest = doc.Ttc - doc.Vers;
        PrintService.PrintPurchaseDocument(doc, _cart.ToList(), owner: FindForm());
    }

    private async Task InitializePageAsync()
    {
        DateTimePicker12.Value = DateTime.Today;
        await LoadSupplierAsync("0001");
        await RefreshStockAndRefAsync();
    }

    private async Task RefreshStockAndRefAsync()
    {
        await RefreshStockAsync();
        try
        {
            var nextRef = await DocumentNumberService.PreviewNextPurchaseRefAsync(_docType);
            AdvLUEdit139.Text = nextRef;
            Edit53.Text = nextRef;
        }
        catch { }
    }

    private async Task RefreshStockAsync()
    {
        try
        {
            var query = !string.IsNullOrWhiteSpace(AdvLUEdit180.Text) ? AdvLUEdit180.Text
                      : !string.IsNullOrWhiteSpace(Edit91.Text) ? Edit91.Text
                      : AdvLUEdit181.Text;
            var rows = await _prodRepo.GetAllAsync(query);
            DBGrid11.DataSource = rows.ToList();
        }
        catch { }
    }

    private async Task SetDocTypeAsync(string typ)
    {
        _docType = string.IsNullOrWhiteSpace(typ) ? "bon" : typ.Trim();
        LUCombo18.Text = _docType;
        await RefreshStockAndRefAsync();
    }

    private async Task PickSupplierAsync()
    {
        using var dlg = new SupplierListForm();
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.SelectedSupplier != null)
        {
            await ApplySupplierAsync(dlg.SelectedSupplier);
        }
    }

    private async Task LoadSupplierAsync(string nfour)
    {
        try
        {
            var sup = await _supRepo.GetByCodeAsync(nfour) ?? new Supplier { Nfour = nfour, Raison = "Fournisseur Divers" };
            await ApplySupplierAsync(sup);
        }
        catch { }
    }

    private async Task ApplySupplierAsync(Supplier supplier)
    {
        _selectedSupplier = supplier;
        Edit81.Text = supplier.Nfour;
        Edit80.Text = supplier.Raison;
        try
        {
            var bal = await _supRepo.GetBalanceSummaryAsync(supplier.Nfour);
            _supplierOldCredit = bal.Credit;
            AdvLUEdit178.Text = _supplierOldCredit.ToString("0.00", CultureInfo.InvariantCulture);
            UpdateSupplierNewBalance();
        }
        catch { }
    }

    private void LoadSelectedProduct()
    {
        if (DBGrid11.CurrentRow?.DataBoundItem is not Product p) return;
        _selectedProduct = p;
        GradientLabel242.Text = p.Desi;
        Edit95.Text = p.Idref;
        AdvLUEdit52.Text = p.Barcod;
        Edit96.Text = "1";
        AdvLUEdit93.Text = "0";
        Edit97.Text = p.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit147.Text = p.Pu.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit148.Text = p.Pch.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void AddLineToCart()
    {
        if (_selectedProduct == null) return;
        var qe = ParseDbl(Edit96.Text, 1);
        var ue = ParseDbl(AdvLUEdit93.Text);
        var pe = ParseDec(Edit97.Text);
        var pv1 = ParseDec(AdvLUEdit147.Text);
        var pv2 = ParseDec(AdvLUEdit148.Text);
        var qu = _selectedProduct.Qu > 0 ? _selectedProduct.Qu : (short)1;
        var amount = StockHelper.ComputeLineAmount(pe, qe, ue, qu);

        _cart.Add(new PurchaseLine
        {
            Nbr = _cart.Count + 1,
            Idref = _selectedProduct.Idref,
            Nomp = _selectedProduct.Desi,
            Pe = pe,
            Qe = qe,
            Ue = ue,
            Mt = amount,
            Mont = amount,
            Pv1 = pv1,
            Pv2 = pv2,
            Typ = _docType,
            Dat = DateTimePicker12.Value.Date
        });

        ReindexCart();
        RecalculateTotals();
    }

    private void LoadSelectedCartLine()
    {
        if (DBGrid12.CurrentRow?.DataBoundItem is not PurchaseLine line) return;
        GradientLabel246.Text = line.Nomp;
        Edit98.Text = line.Idref;
        Edit99.Text = line.Qe.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit94.Text = line.Ue.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit95.Text = line.Pe.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void UpdateSelectedCartLine()
    {
        if (DBGrid12.CurrentRow?.DataBoundItem is not PurchaseLine line) return;
        line.Qe = ParseDbl(Edit99.Text, 1);
        line.Ue = ParseDbl(AdvLUEdit94.Text);
        line.Pe = ParseDec(AdvLUEdit95.Text);
        var amount = StockHelper.ComputeLineAmount(line.Pe, line.Qe, line.Ue, 1);
        line.Mont = amount;
        line.Mt = amount;
        DBGrid12.Refresh();
        RecalculateTotals();
    }

    private void RemoveSelectedCartLine()
    {
        if (DBGrid12.CurrentRow?.DataBoundItem is not PurchaseLine line) return;
        _cart.Remove(line);
        ReindexCart();
        RecalculateTotals();
    }

    private void ReindexCart()
    {
        var i = 1;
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
            var ht = ParseDec(Edit90.Text);
            _syncing = true;
            cxCheckBox3.Checked = dlg.RemisePercent > 0;
            AdvLUEdit166.Text = Math.Round(ht * (decimal)(dlg.RemisePercent / 100.0), 2).ToString("0.00", CultureInfo.InvariantCulture);
            cxCheckBox2.Checked = dlg.TvaPercent > 0;
            var net = Math.Max(0m, ht - ParseDec(AdvLUEdit166.Text));
            AdvLUEdit165.Text = Math.Round(net * (decimal)(dlg.TvaPercent / 100.0), 2).ToString("0.00", CultureInfo.InvariantCulture);
            _syncing = false;
            RecalculateTotals(keepManual: true);
        }
    }

    private void RecalculateTotals(bool keepManual = false)
    {
        _syncing = true;
        var ht = _cart.Sum(l => l.Mont);
        Edit90.Text = ht.ToString("0.00", CultureInfo.InvariantCulture);

        decimal rms = cxCheckBox3.Checked ? ParseDec(AdvLUEdit166.Text) : 0m;
        if (!cxCheckBox3.Checked) AdvLUEdit166.Text = "0.00";
        var afterRms = Math.Max(0m, ht - rms);

        decimal tva;
        if (cxCheckBox2.Checked)
        {
            if (!keepManual || ParseDec(AdvLUEdit165.Text) == 0m)
            {
                tva = Math.Round(afterRms * (decimal)(SessionService.Instance.Settings.Tva / 100.0), 2);
                AdvLUEdit165.Text = tva.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                tva = ParseDec(AdvLUEdit165.Text);
            }
        }
        else
        {
            tva = 0m;
            AdvLUEdit165.Text = "0.00";
        }

        decimal timbre = 0m;
        if (cxCheckBox1.Checked)
        {
            if (!keepManual || ParseDec(AdvLUEdit192.Text) == 0m)
            {
                timbre = Math.Round((afterRms + tva) * 0.01m, 2);
                AdvLUEdit192.Text = timbre.ToString("0.00", CultureInfo.InvariantCulture);
            }
            else
            {
                timbre = ParseDec(AdvLUEdit192.Text);
            }
        }
        else
        {
            AdvLUEdit192.Text = "0.00";
        }

        var ttc = Math.Round(afterRms + tva + timbre, 2);
        AdvLUEdit167.Text = ttc.ToString("0.00", CultureInfo.InvariantCulture);
        if (ToggleSwitch25.Checked)
            AdvLUEdit1.Text = AdvLUEdit167.Text;
        _syncing = false;

        UpdateSupplierNewBalance();
    }

    private void UpdateSupplierNewBalance()
    {
        var ttc = ParseDec(AdvLUEdit167.Text);
        var vers = ParseDec(AdvLUEdit1.Text);
        var bal = _docType.Equals("CMD", StringComparison.OrdinalIgnoreCase)
            ? _supplierOldCredit
            : _supplierOldCredit + (ttc - vers);
        AdvLUEdit179.Text = bal.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async Task SavePurchaseAsync()
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Veuillez ajouter au moins un produit.", "Achat", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var nfour = string.IsNullOrWhiteSpace(Edit81.Text) ? "0001" : Edit81.Text.Trim();
        var doc = new PurchaseDocument
        {
            DateR = DateTimePicker12.Value.Date,
            Nfour = nfour,
            Raison = _selectedSupplier?.Raison ?? Edit80.Text.Trim(),
            Typ = _docType,
            Rms = cxCheckBox3.Checked ? ParseDec(AdvLUEdit166.Text) : 0m,
            Tvan = cxCheckBox2.Checked ? SessionService.Instance.Settings.Tva : 0,
            Tva = cxCheckBox2.Checked ? ParseDec(AdvLUEdit165.Text) : 0m,
            Tmbn = cxCheckBox1.Checked ? 1 : 0,
            Tmbr = cxCheckBox1.Checked ? ParseDec(AdvLUEdit192.Text) : 0m,
            Vers = ParseDec(AdvLUEdit1.Text)
        };

        var created = await _purchaseRepo.CreateAsync(doc, _cart.ToList(), SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage($"Bon d'achat {created.Ref} enregistré.", FindForm());

        ClearCart();
        await LoadSupplierAsync(nfour);
        await RefreshStockAndRefAsync();
    }

    private void ClearCart()
    {
        _cart.Clear();
        GradientLabel246.Text = "------";
        ToggleSwitch25.Checked = false;
        AdvLUEdit1.Text = "0.00";
        RecalculateTotals();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
