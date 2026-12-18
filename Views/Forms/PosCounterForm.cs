using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Services.Hardware;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class PosCounterForm : Form
{
    private readonly ProductRepository _prodRepo = new();
    private readonly ClientRepository _clientRepo = new();
    private readonly PosRepository _posRepo = new();
    private readonly BindingList<PosLine> _cart = [];
    private readonly System.Windows.Forms.Timer _clockTimer = new() { Interval = 1000 };

    private Client _client = new() { Nclient = "0001", Raison = "CLIENTCOMPTOIR" };
    private int _station = 1;
    private Dictionary<string, string> _favRefs = new(StringComparer.OrdinalIgnoreCase);
    private decimal _remiseAmount;

    public PosCounterForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        DBGrid4.DataSource = _cart;
        DBGrid4.Visible = true;
        DBGrid4.BringToFront();
        foreach (DataGridViewColumn col in DBGrid4.Columns)
        {
            if (string.IsNullOrWhiteSpace(col.HeaderText) ||
                col.DataPropertyName is "Qt" or "Alert" or "qt" or "al" ||
                col.HeaderText is "qt" or "al")
            {
                col.Visible = false;
            }
        }

        DBAdvGrid2.AutoGenerateColumns = false;
        DBAdvGrid2.Visible = false;

        ToggleSwitch1.Checked = true;

        _clockTimer.Tick += (_, _) =>
        {
            Label2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            Label3.Text = DateTime.Now.ToString("HH:mm:ss");
        };

        Load += async (_, _) =>
        {
            _clockTimer.Start();
            Label2.Text = DateTime.Now.ToString("dd/MM/yyyy");
            Label3.Text = DateTime.Now.ToString("HH:mm:ss");
            Label8.Text = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN";
        _station = Math.Clamp(HardwareSettings.Load().PosTerminalNumber, 1, 99);
        GradientLabel19.Text = _station.ToString("D2");
            ApplyRoleRestrictions();
            await LoadClientAsync("0001");
            await RefreshRefAndFavoritesAsync();
            await RefreshRecentSalesAsync();
            barctxt.Focus();
        };

        FormClosed += (_, _) => _clockTimer.Dispose();

        barctxt.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LookupAndAddBarcodeAsync(barctxt.Text);
                barctxt.Text = string.Empty;
            }
        };

        DBGrid4.SelectionChanged += (_, _) => PreviewSelectedLine();
        DBGrid4.CellEndEdit += (_, e) =>
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            var line = _cart[e.RowIndex];
            line.Mont = StockHelper.ComputeLineAmount(line.Pv, line.Qv, line.Uv, 0, line.Rms);
            line.Mt = (double)line.Mont;
            line.Profi = Math.Round((line.Pv - line.Pa) * StockHelper.EffectiveQty(line.Qv, line.Uv, 0), 2);
            DBGrid4.Refresh();
            PreviewSelectedLine();
            RecalculateTotals();
            UpdatePoleDisplay();
        };
        AdvGlowButton24.Click += (_, _) => PickProductFromList();
        AdvGlowButton7.Click += (_, _) => PickProductFromList();
        AdvMetroButton25.Click += (_, _) => PickProductFromList();
        AdvGlowButton14.Click += (_, _) => ApplyDiscountDialog();
        AdvGlowButton13.Click += (_, _) => RemoveSelectedCartLine();
        AdvGlowButton10.Click += (_, _) => RemoveSelectedCartLine();
        AdvMetroButton1.Click += (_, _) => StepSelectedLineQty(1);
        AdvMetroButton2.Click += (_, _) => StepSelectedLineQty(-1);
        AdvShapeButton3.Click += (_, _) => MoveGridSelection(-1);
        AdvShapeButton2.Click += (_, _) => MoveGridSelection(1);
        AdvGlowButton2.Click += (_, _) => ClearCart();
        AdvGlowButton3.Click += async (_, _) => await CompleteSaleAsync();
        AdvGlowButton6.Click += (_, _) => Close();
        AdvGlowButton9.Click += (_, _) => TriggerOpenCashDrawer();
        AdvGlowButton5.Click += (_, _) => NavigationService.Instance.ShowModalForm("CashRegisterForm", this, true);
        AdvGlowButton1.Click += (_, _) => AddMiscellaneousItem();
        AdvGlowButton12.Click += (_, _) => ToggleAutoPrintFlag();
        AdvGlowButton8.Click += (_, _) => UpdatePoleDisplay();

        AdvGlowButton19.Click += async (_, _) =>
        {
            await RefreshRecentSalesAsync();
            DBAdvGrid2.Visible = true;
            DBAdvGrid2.BringToFront();
        };
        AdvGlowButton20.Click += (_, _) => DBAdvGrid2.Visible = false;
        AdvGlowButton4.Click += async (_, _) =>
        {
            await RefreshRecentSalesAsync();
            DBAdvGrid2.Visible = !DBAdvGrid2.Visible;
            if (DBAdvGrid2.Visible) DBAdvGrid2.BringToFront();
        };

        AdvGlowButton17.Click += async (_, _) => await HoldOrRecallSlipAsync();
        AdvMetroButton14.Click += async (_, _) => await PickClientAsync();
        AdvMetroButton3.Click += (_, _) =>
        {
            using var dlg = new TablesSelectorForm();
            if (dlg.ShowDialog(this) == DialogResult.OK && !string.IsNullOrWhiteSpace(dlg.SelectedTable))
                GradientLabel18.Text = dlg.SelectedTable;
        };
        AdvGlowButton11.Click += (_, _) =>
        {
            using var dlg = new TotalsSummaryForm();
            dlg.LoadLines(_cart.ToList());
            dlg.ShowDialog(this);
        };
        AdvGlowButton15.Click += (_, _) =>
        {
            if (_cart.Count == 0) return;
            var net = GetNetPayable();
            var doc = new PosDocument
            {
                Ref = Edit6.Text,
                DateF = DateTime.Today,
                Tim = DateTime.Now.ToString("HH:mm:ss"),
                Nclient = _client.Nclient,
                Raison = _client.Raison,
                Mont = net,
                Rms = _remiseAmount,
                Vers = ToggleSwitch1.Checked ? net : 0m
            };
            doc.Rest = Math.Max(0m, doc.Mont - doc.Vers);
            PrintService.PrintPosReceipt(doc, _cart.ToList(), this);
        };
        ToggleSwitch1.CheckedChanged += (_, _) =>
        {
            if (ToggleSwitch1.Checked)
                AdvLUEdit48.Text = GetNetPayable().ToString("0.00", CultureInfo.InvariantCulture);
            else
                AdvLUEdit48.Text = "0.00";
        };
        ToggleSwitch2.CheckedChanged += (_, _) =>
        {
            if (ToggleSwitch2.Checked)
                AdvLUEdit48.Text = "0.00";
        };

        var favButtons = new[]
        {
            fav1, fav2, fav3, fav4, fav5, fav6, fav7, fav8,
            fav9, fav10, fav11, fav12, fav13, fav14, fav15, fav16
        };
        foreach (var btn in favButtons)
        {
            btn.Click += async (_, _) => await HandleFavoriteClickAsync(btn);
        }

        KeyDown += async (_, e) =>
        {
            switch (e.KeyCode)
            {
                case Keys.F1:
                case Keys.F12:
                    PickProductFromList();
                    e.Handled = true;
                    break;
                case Keys.F2:
                    ApplyDiscountDialog();
                    e.Handled = true;
                    break;
                case Keys.F3:
                    await CompleteSaleAsync();
                    e.Handled = true;
                    break;
                case Keys.F4:
                    ClearCart();
                    e.Handled = true;
                    break;
                case Keys.F5:
                    RemoveSelectedCartLine();
                    e.Handled = true;
                    break;
                case Keys.F6:
                    TriggerOpenCashDrawer();
                    e.Handled = true;
                    break;
                case Keys.F7:
                    ToggleAutoPrintFlag();
                    e.Handled = true;
                    break;
                case Keys.F9:
                    NavigationService.Instance.ShowModalForm("CashRegisterForm", this, true);
                    e.Handled = true;
                    break;
                case Keys.F10:
                    AddMiscellaneousItem();
                    e.Handled = true;
                    break;
                case Keys.F11:
                    await HoldOrRecallSlipAsync();
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    Close();
                    e.Handled = true;
                    break;
            }
        };
    }

    private async Task RefreshRefAndFavoritesAsync()
    {
        try
        {
            Edit6.Text = await DocumentNumberService.PreviewNextPosRefAsync(_station);
            var favs = await _posRepo.GetFavoritesAsync();
            _favRefs.Clear();
            foreach (var f in favs)
            {
                if (!string.IsNullOrWhiteSpace(f.Btn) && !string.IsNullOrWhiteSpace(f.Nom))
                    _favRefs[f.Btn] = f.Nom;
            }
        }
        catch { }
    }

    private async Task RefreshRecentSalesAsync()
    {
        try
        {
            var sales = await _posRepo.GetRecentSalesAsync(DateTime.Today, _station);
            DBAdvGrid2.DataSource = sales.ToList();
        }
        catch { }
    }

    private async Task LoadClientAsync(string nclient)
    {
        try
        {
            var c = await _clientRepo.GetByCodeAsync(nclient);
            _client = c ?? new Client { Nclient = nclient, Raison = "CLIENTCOMPTOIR" };
            Edit1.Text = _client.Nclient;
            GradientLabel20.Text = string.IsNullOrWhiteSpace(_client.Raison) ? "CLIENTCOMPTOIR" : _client.Raison;
        }
        catch { }
    }

    private async Task PickClientAsync()
    {
        using var dlg = new ClientSearchForm();
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedClient != null)
        {
            _client = dlg.SelectedClient;
            Edit1.Text = _client.Nclient;
            GradientLabel20.Text = _client.Raison;
        }
    }

    private async Task LookupAndAddBarcodeAsync(string code)
    {
        var clean = (code ?? string.Empty).Trim();
        if (string.IsNullOrEmpty(clean)) return;

        var product = await _prodRepo.GetByBarcodeAsync(clean) ?? await _prodRepo.GetByRefAsync(clean);
        if (product != null)
        {
            AddOrIncrementProduct(product);
            return;
        }

        if (ScaleBarcodeParser.TryParse(clean, null, out var scaleRes))
        {
            var scaleProd = await _prodRepo.GetByRefAsync(scaleRes.PluTrimmed)
                ?? await _prodRepo.GetByRefAsync(scaleRes.PluTrimmed.PadLeft(4, '0'))
                ?? await _prodRepo.GetByRefAsync(scaleRes.PluPadded5)
                ?? await _prodRepo.GetByBarcodeAsync(scaleRes.PluPadded5);
            if (scaleProd != null)
            {
                AddOrIncrementProduct(scaleProd, scaleRes.WeightKg ?? 1, scaleRes.EncodedPrice);
                return;
            }
        }

        MessageBox.Show($"Produit introuvable : {clean}", "Comptoir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void PickProductFromList()
    {
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedProduct != null)
        {
            AddOrIncrementProduct(dlg.SelectedProduct);
        }
    }

    private async Task HandleFavoriteClickAsync(GlowButton btn)
    {
        if (!_favRefs.TryGetValue(btn.Name, out var prodRef) || string.IsNullOrWhiteSpace(prodRef))
        {
            using var dlg = new ProductListForm();
            if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedProduct != null)
            {
                await _posRepo.SaveFavoriteAsync(btn.Name, dlg.SelectedProduct.Idref);
                _favRefs[btn.Name] = dlg.SelectedProduct.Idref;
                btn.Text = dlg.SelectedProduct.Desi.Length > 12 ? dlg.SelectedProduct.Desi[..12] : dlg.SelectedProduct.Desi;
                AddOrIncrementProduct(dlg.SelectedProduct);
            }
            return;
        }

        var prod = await _prodRepo.GetByRefAsync(prodRef);
        if (prod != null) AddOrIncrementProduct(prod);
    }

    private void AddOrIncrementProduct(Product product, double qty = 1, decimal? overrideTotal = null)
    {
        var pv = product.Pch > 0 ? product.Pch : product.Pu;
        var existing = overrideTotal.HasValue
            ? null
            : _cart.FirstOrDefault(l => string.Equals(l.Idref, product.Idref, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Qv += qty;
            existing.Mont = StockHelper.ComputeLineAmount(existing.Pv, existing.Qv, existing.Uv, product.Qu, existing.Rms);
            existing.Mt = (double)existing.Mont;
            existing.Profi = Math.Round((existing.Pv - existing.Pa) * StockHelper.EffectiveQty(existing.Qv, existing.Uv, product.Qu), 2);
            DBGrid4.Refresh();
        }
        else
        {
            var mont = overrideTotal ?? StockHelper.ComputeLineAmount(pv, qty, 0, product.Qu);
            var effQty = StockHelper.EffectiveQty(qty, 0, product.Qu);
            _cart.Add(new PosLine
            {
                Nbr = _cart.Count + 1,
                Idref = product.Idref,
                Nomp = product.Desi,
                Cb = product.Barcod,
                Pv = overrideTotal.HasValue && qty > 0 ? Math.Round(overrideTotal.Value / (decimal)qty, 2) : pv,
                Pa = product.Pa,
                Qv = qty,
                Uv = 0,
                Mt = (double)mont,
                Mont = mont,
                Profi = Math.Round(mont - (product.Pa * effQty), 2),
                Qt = product.Qt,
                U = product.U,
                Alert = product.Alert,
                Rev = product.Rev,
                Datexp = product.Datexp,
                Exp = product.Exp,
                Dat = DateTime.Today
            });
        }

        GradientLabel1.Text = product.Desi;
        GradientLabel5.Text = qty.ToString("0.###", CultureInfo.InvariantCulture);
        GradientLabel6.Text = pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel29.Text = product.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        GradientLabel23.Text = pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel30.Text = UserPermissionsService.Current.AllowViewProfitAndPurchaseCost
            ? product.Pa.ToString("0.00", CultureInfo.InvariantCulture)
            : "****";

        RecalculateTotals();
        UpdatePoleDisplay();
    }

    private void PreviewSelectedLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not PosLine line) return;
        GradientLabel1.Text = line.Nomp;
        GradientLabel5.Text = line.Qv.ToString("0.##", CultureInfo.InvariantCulture);
        GradientLabel6.Text = line.Pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel29.Text = line.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        GradientLabel23.Text = line.Pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel30.Text = UserPermissionsService.Current.AllowViewProfitAndPurchaseCost
            ? line.Pa.ToString("0.00", CultureInfo.InvariantCulture)
            : "****";
    }

    private void RemoveSelectedCartLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not PosLine line) return;
        _cart.Remove(line);
        var i = 1;
        foreach (var l in _cart) l.Nbr = i++;
        if (_cart.Count == 0) _remiseAmount = 0m;
        RecalculateTotals();
        UpdatePoleDisplay();
    }

    private void StepSelectedLineQty(double delta)
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not PosLine line) return;
        var nextQty = line.Qv + delta;
        if (nextQty <= 0)
        {
            RemoveSelectedCartLine();
            return;
        }
        line.Qv = nextQty;
        line.Mont = StockHelper.ComputeLineAmount(line.Pv, line.Qv, line.Uv, 0, line.Rms);
        line.Mt = (double)line.Mont;
        line.Profi = Math.Round((line.Pv - line.Pa) * StockHelper.EffectiveQty(line.Qv, line.Uv, 0), 2);
        DBGrid4.Refresh();
        PreviewSelectedLine();
        RecalculateTotals();
        UpdatePoleDisplay();
    }

    private void MoveGridSelection(int delta)
    {
        if (DBGrid4.Rows.Count == 0) return;
        int idx = DBGrid4.CurrentRow?.Index ?? 0;
        int next = Math.Clamp(idx + delta, 0, DBGrid4.Rows.Count - 1);
        DBGrid4.ClearSelection();
        DBGrid4.CurrentCell = DBGrid4.Rows[next].Cells.Cast<DataGridViewCell>().First(c => c.Visible);
        DBGrid4.Rows[next].Selected = true;
        PreviewSelectedLine();
    }

    private void ApplyDiscountDialog()
    {
        var gross = _cart.Sum(l => l.Mont);
        if (gross <= 0m) return;

        using var dlg = new DiscountEntryForm
        {
            BasePrice = gross
        };
        if (dlg.ShowDialog(this) == DialogResult.OK)
        {
            _remiseAmount = dlg.DiscountAmount;
            RecalculateTotals();
        }
    }

    private decimal GetNetPayable() => Math.Max(0m, _cart.Sum(l => l.Mont) - _remiseAmount);

    private void RecalculateTotals()
    {
        var gross = _cart.Sum(l => l.Mont);
        var net = Math.Max(0m, gross - _remiseAmount);

        GradientLabel7.Text = $"{gross:0.00} DA";
        GradientLabel8.Text = $"{_remiseAmount:0.00} DA";
        GradientLabel9.Text = $"{net:0.00} DA";
        desilab.Text = $"{net:0.00} DA";

        if (ToggleSwitch1.Checked)
        {
            AdvLUEdit48.Text = net.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }

    private static string PendingSnapshotDir => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "GStockSW4", "PendingSlips");

    private sealed record PendingCartSnapshot(string Nclient, decimal Remise, List<PosLine> Lines);

    private async Task HoldOrRecallSlipAsync()
    {
        if (_cart.Count > 0)
        {
            var id = await _posRepo.HoldSlipAsync(new PendingSlip
            {
                NmrB = Edit6.Text,
                Poste = _station.ToString("D2"),
                Occup = $"{_cart.Count} art. ({GetNetPayable():0.00} DA)",
                Nclient = _client.Nclient,
                Typ = "Comptoir"
            });

            Directory.CreateDirectory(PendingSnapshotDir);
            var snap = new PendingCartSnapshot(_client.Nclient, _remiseAmount, _cart.ToList());
            await File.WriteAllTextAsync(
                Path.Combine(PendingSnapshotDir, $"{id}.json"),
                JsonSerializer.Serialize(snap));

            ClearCart();
            await LoadClientAsync("0001");
            SuccessMessageForm.ShowMessage($"Ticket mis en attente (N° {id}).", this);
            return;
        }

        using var dlg = new PendingListForm();
        if (dlg.ShowDialog(this) != DialogResult.OK || dlg.SelectedSlip == null)
            return;

        var slip = dlg.SelectedSlip;
        var snapPath = Path.Combine(PendingSnapshotDir, $"{slip.Id}.json");
        if (File.Exists(snapPath))
        {
            var snap = JsonSerializer.Deserialize<PendingCartSnapshot>(await File.ReadAllTextAsync(snapPath));
            if (snap != null)
            {
                _cart.Clear();
                foreach (var l in snap.Lines) _cart.Add(l);
                _remiseAmount = snap.Remise;
                await LoadClientAsync(string.IsNullOrWhiteSpace(snap.Nclient) ? slip.Nclient : snap.Nclient);
                RecalculateTotals();
                UpdatePoleDisplay();
            }
            try { File.Delete(snapPath); } catch { }
        }
        else if (!string.IsNullOrWhiteSpace(slip.Nclient))
        {
            await LoadClientAsync(slip.Nclient);
        }

        await _posRepo.DeletePendingSlipAsync(slip.Id);
    }

    private async Task CompleteSaleAsync()
    {
        if (_cart.Count == 0)
        {
            MessageBox.Show("Panier vide.", "Comptoir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var net = GetNetPayable();
        var vers = ToggleSwitch1.Checked
            ? net
            : Math.Max(0m, decimal.TryParse(AdvLUEdit48.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m);

        var doc = new PosDocument
        {
            DateF = DateTime.Today,
            Nclient = _client.Nclient,
            Raison = _client.Raison,
            Rms = _remiseAmount,
            Vers = vers,
            Tablnbr = GradientLabel18.Text == "------" ? "" : GradientLabel18.Text
        };

        var cartSnapshot = _cart.ToList();
        var saved = await _posRepo.CompleteSaleAsync(doc, cartSnapshot, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN", _station);
        var hw = HardwareSettings.Load();
        if (hw.CashDrawerEnabled && hw.CashDrawerAutoOpenOnPosSale && !hw.PosUseRawEscPos)
            RawPrinterService.OpenCashDrawer(string.IsNullOrWhiteSpace(hw.CashDrawerPrinterName) ? hw.PosPrinterName : hw.CashDrawerPrinterName);
        if (hw.PosAutoPrintOnSale)
            PrintService.PrintPosReceipt(saved, cartSnapshot, this, directPrint: true);

        SuccessMessageForm.ShowMessage($"Vente Comptoir N° {saved.Ref} validée ({saved.Mont:0.00} DA).", this);

        ClearCart();
        await RefreshRefAndFavoritesAsync();
        await RefreshRecentSalesAsync();
        barctxt.Focus();
    }

    private void TriggerOpenCashDrawer()
    {
        var hw = HardwareSettings.Load();
        if (!hw.CashDrawerEnabled) return;
        var prn = string.IsNullOrWhiteSpace(hw.CashDrawerPrinterName) ? hw.PosPrinterName : hw.CashDrawerPrinterName;
        var (ok, msg) = RawPrinterService.OpenCashDrawer(prn);
        if (!ok)
            GradientLabel1.Text = msg;
    }

    private void ToggleAutoPrintFlag()
    {
        var hw = HardwareSettings.Load();
        hw.PosAutoPrintOnSale = !hw.PosAutoPrintOnSale;
        HardwareSettings.Save(hw);
        AdvGlowButton12.Text = hw.PosAutoPrintOnSale ? "ON. (F7)" : "OFF. (F7)";
    }

    private void UpdatePoleDisplay()
    {
        var hw = HardwareSettings.Load();
        if (!hw.PoleDisplayEnabled) return;
        var top = GradientLabel1.Text == "------" ? "GSTOCK COMPTOIR" : GradientLabel1.Text;
        SerialHardwareService.SendToPoleDisplay(hw.PoleDisplayComPort, top, $"Total: {GetNetPayable():0.00} DA");
    }

    private void AddMiscellaneousItem()
    {
        using var dlg = new DiscountEntryForm { BasePrice = 100m, Text = "Article Divers (Prix DA)" };
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.DiscountAmount > 0m)
        {
            var div = new Product { Idref = "D", Desi = "DIVER", Pch = dlg.DiscountAmount, Pu = dlg.DiscountAmount, Pa = 0m, Qu = 1 };
            AddOrIncrementProduct(div, 1, dlg.DiscountAmount);
        }
    }

    private void ApplyRoleRestrictions()
    {
        var canSeeCost = UserPermissionsService.Current.AllowViewProfitAndPurchaseCost;
        GradientLabel28.Visible = canSeeCost;
        GradientLabel30.Visible = canSeeCost;
        AdvGlowButton11.Visible = canSeeCost;
        AdvGlowButton5.Visible = canSeeCost;
    }

    private void ClearCart()
    {
        _cart.Clear();
        _remiseAmount = 0m;
        ToggleSwitch1.Checked = true;
        GradientLabel1.Text = "------";
        GradientLabel5.Text = "0";
        GradientLabel6.Text = "0.00";
        RecalculateTotals();
    }
}
