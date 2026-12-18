using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageCamionChargement : UserControl
{
    private readonly ProductRepository _prodRepo = new();
    private readonly TruckRepository _truckRepo = new();
    private readonly TruckLoadingRepository _loadingRepo = new();
    private readonly BindingList<TruckChargeLine> _cart = [];

    private Product? _selectedProduct;
    private Truck? _selectedTruck;
    private decimal _oldTruckCredit;

    public PageCamionChargement()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        SplitView4.Dock = DockStyle.Left;
        SplitView4.Width = 332;
        P25.BringToFront();

        DBGrid16.AutoGenerateColumns = false;
        DBGrid15.AutoGenerateColumns = false;
        DBGrid15.DataSource = _cart;

        Load += async (_, _) => await InitializePageAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshStockAndRefAsync();
        };

        AdvLUEdit188.TextChanged += async (_, _) => await RefreshStockAsync();
        Edit115.TextChanged += async (_, _) => await RefreshStockAsync();
        AdvLUEdit137.TextChanged += async (_, _) => await RefreshStockAsync();

        DBGrid16.SelectionChanged += (_, _) => LoadSelectedProduct();
        DBGrid16.DoubleClick += (_, _) => AddLineToCart();
        DBGrid15.SelectionChanged += (_, _) => LoadSelectedCartLine();

        Image25.Click += async (_, _) => await PickTruckAsync();
        AdvMetroButton49.Click += async (_, _) => await PickTruckAsync();

        BitBtn33.Click += (_, _) => AddLineToCart();
        AdvGlowButton106.Click += (_, _) => UpdateSelectedCartLine();
        BitBtn32.Click += (_, _) => RemoveSelectedCartLine();

        AdvGlowButton88.Click += async (_, _) => await SaveLoadingAsync();
        BitBtn31.Click += async (_, _) => await SaveLoadingAsync();
        AdvGlowButton89.Click += (_, _) => ClearCart();

        AdvGlowButton94.Click += (_, _) =>
        {
            using var f = new LoadingSlipListForm();
            f.ShowDialog(FindForm());
        };
        AdvGlowButton114.Click += (_, _) =>
        {
            using var f = new ReturnSlipListForm();
            f.ShowDialog(FindForm());
        };
        BitBtn30.Click += (_, _) =>
        {
            if (_cart.Count == 0) return;
            var doc = new TruckLoadingDocument
            {
                Ref = AdvLUEdit131.Text,
                DateFc = DateTimePicker4.Value.Date,
                Idca = Edit42.Text.Trim(),
                Driver = Edit45.Text.Trim(),
                Seller = Edit40.Text.Trim(),
                Mont = _cart.Sum(x => x.Montc)
            };
            PrintService.PrintTruckSlip(doc, _cart.ToList(), owner: FindForm());
        };
    }

    private async Task InitializePageAsync()
    {
        DateTimePicker4.Value = DateTime.Today;
        var trucks = await _truckRepo.GetAllAsync();
        if (trucks.Count > 0)
            await ApplyTruckAsync(trucks[0]);
        await RefreshStockAndRefAsync();
    }

    private async Task RefreshStockAndRefAsync()
    {
        await RefreshStockAsync();
        try
        {
            var nextRef = await DocumentNumberService.PreviewNextTruckLoadingRefAsync();
            Edit113.Text = nextRef;
            AdvLUEdit131.Text = nextRef;
        }
        catch { }
    }

    private async Task RefreshStockAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(AdvLUEdit188.Text) ? AdvLUEdit188.Text
                  : !string.IsNullOrWhiteSpace(Edit115.Text) ? Edit115.Text
                  : AdvLUEdit137.Text;
            DBGrid16.DataSource = (await _prodRepo.GetAllAsync(q)).ToList();
        }
        catch { }
    }

    private async Task PickTruckAsync()
    {
        using var dlg = new TruckListForm();
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.SelectedTruck != null)
        {
            await ApplyTruckAsync(dlg.SelectedTruck);
        }
    }

    private async Task ApplyTruckAsync(Truck truck)
    {
        _selectedTruck = truck;
        Edit42.Text = truck.Idca;
        Edit45.Text = truck.Driver;
        Edit40.Text = truck.Seller;
        try
        {
            var bal = await _truckRepo.GetBalanceSummaryAsync(truck.Idca);
            _oldTruckCredit = bal.Credit;
            AdvLUEdit170.Text = _oldTruckCredit.ToString("0.00", CultureInfo.InvariantCulture);
            UpdateTotals();
        }
        catch { }
    }

    private void LoadSelectedProduct()
    {
        if (DBGrid16.CurrentRow?.DataBoundItem is not Product p) return;
        _selectedProduct = p;
        GradientLabel240.Text = p.Desi;
        Edit116.Text = p.Idref;
        Edit26.Text = p.Barcod;
        Edit117.Text = "1";
        Edit125.Text = "0";
        Edit145.Text = p.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        Edit118.Text = (p.Pch > 0 ? p.Pch : p.Pu).ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit8.Text = "0.00";
    }

    private void AddLineToCart()
    {
        if (_selectedProduct == null) return;
        var qc = ParseDbl(Edit117.Text, 1);
        var uc = ParseDbl(Edit125.Text);
        var pc = ParseDec(Edit118.Text);
        var pa = ParseDec(Edit145.Text);
        var rms = ParseDbl(AdvLUEdit8.Text);
        var qu = _selectedProduct.Qu > 0 ? _selectedProduct.Qu : (short)1;

        var mont = StockHelper.ComputeLineAmount(pc, qc, uc, qu, rms);
        var prof = Math.Round((pc - pa) * StockHelper.EffectiveQty(qc, uc, qu), 2);

        _cart.Add(new TruckChargeLine
        {
            Nbrc = _cart.Count + 1,
            Idref = _selectedProduct.Idref,
            Nompc = _selectedProduct.Desi,
            Pc = pc,
            Pa = pa,
            Qc = qc,
            Uc = uc,
            Mt = (double)mont,
            Montc = mont,
            Profic = prof,
            Rms = rms,
            Dat = DateTimePicker4.Value.Date
        });

        Reindex();
        UpdateTotals();
    }

    private void LoadSelectedCartLine()
    {
        if (DBGrid15.CurrentRow?.DataBoundItem is not TruckChargeLine l) return;
        Edit110.Text = l.Idref;
        Edit111.Text = l.Qc.ToString("0.##", CultureInfo.InvariantCulture);
        Edit126.Text = l.Uc.ToString("0.##", CultureInfo.InvariantCulture);
        Edit112.Text = l.Pc.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit9.Text = l.Rms.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void UpdateSelectedCartLine()
    {
        if (DBGrid15.CurrentRow?.DataBoundItem is not TruckChargeLine l) return;
        l.Qc = ParseDbl(Edit111.Text, 1);
        l.Uc = ParseDbl(Edit126.Text);
        l.Pc = ParseDec(Edit112.Text);
        l.Rms = ParseDbl(AdvLUEdit9.Text);
        var mont = StockHelper.ComputeLineAmount(l.Pc, l.Qc, l.Uc, 1, l.Rms);
        l.Montc = mont;
        l.Mt = (double)mont;
        DBGrid15.Refresh();
        UpdateTotals();
    }

    private void RemoveSelectedCartLine()
    {
        if (DBGrid15.CurrentRow?.DataBoundItem is not TruckChargeLine l) return;
        _cart.Remove(l);
        Reindex();
        UpdateTotals();
    }

    private void Reindex()
    {
        var i = 1;
        foreach (var l in _cart) l.Nbrc = i++;
    }

    private void UpdateTotals()
    {
        var total = _cart.Sum(l => l.Montc);
        Edit114.Text = total.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit171.Text = (_oldTruckCredit + total).ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async Task SaveLoadingAsync()
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Veuillez ajouter au moins un produit au chargement.", "Camion", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (string.IsNullOrWhiteSpace(Edit42.Text) || Edit42.Text == "0000")
        {
            await PickTruckAsync();
            if (_selectedTruck == null) return;
        }

        var doc = new TruckLoadingDocument
        {
            DateFc = DateTimePicker4.Value.Date,
            Idca = Edit42.Text.Trim(),
            Driver = Edit45.Text.Trim(),
            Seller = Edit40.Text.Trim(),
            Typ = "bon"
        };

        var saved = await _loadingRepo.CreateLoadingAsync(doc, _cart.ToList(), SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage($"Bon de chargement N° {saved.Ref} enregistré.", FindForm());
        ClearCart();
        if (_selectedTruck != null) await ApplyTruckAsync(_selectedTruck);
        await RefreshStockAndRefAsync();
    }

    private void ClearCart()
    {
        _cart.Clear();
        UpdateTotals();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
