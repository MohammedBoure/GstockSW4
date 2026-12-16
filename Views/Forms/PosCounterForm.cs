using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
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
        AdvGlowButton24.Click += (_, _) => PickProductFromList();
        AdvGlowButton7.Click += (_, _) => PickProductFromList();
        AdvMetroButton25.Click += (_, _) => PickProductFromList();
        AdvGlowButton14.Click += (_, _) => ApplyDiscountDialog();
        AdvGlowButton13.Click += (_, _) => RemoveSelectedCartLine();
        AdvGlowButton2.Click += (_, _) => ClearCart();
        AdvGlowButton3.Click += async (_, _) => await CompleteSaleAsync();
        AdvGlowButton6.Click += (_, _) => Close();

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

        AdvGlowButton17.Click += async (_, _) => await HoldCurrentSlipAsync();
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
                case Keys.F11:
                    await HoldCurrentSlipAsync();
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
            Edit6.Text = await DocumentNumberService.PreviewNextPosRefAsync(1);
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
            var sales = await _posRepo.GetRecentSalesAsync(DateTime.Today, 1);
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
        if (product == null)
        {
            MessageBox.Show($"Produit introuvable : {clean}", "Comptoir", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        AddOrIncrementProduct(product);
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

    private void AddOrIncrementProduct(Product product)
    {
        var pv = product.Pu > 0 ? product.Pu : product.Pch;
        var existing = _cart.FirstOrDefault(l => string.Equals(l.Idref, product.Idref, StringComparison.OrdinalIgnoreCase));
        if (existing != null)
        {
            existing.Qv += 1;
            existing.Mont = StockHelper.ComputeLineAmount(existing.Pv, existing.Qv, existing.Uv, product.Qu, existing.Rms);
            existing.Mt = (double)existing.Mont;
            existing.Profi = Math.Round((existing.Pv - existing.Pa) * StockHelper.EffectiveQty(existing.Qv, existing.Uv, product.Qu), 2);
            DBGrid4.Refresh();
        }
        else
        {
            var mont = StockHelper.ComputeLineAmount(pv, 1, 0, product.Qu);
            _cart.Add(new PosLine
            {
                Nbr = _cart.Count + 1,
                Idref = product.Idref,
                Nomp = product.Desi,
                Cb = product.Barcod,
                Pv = pv,
                Pa = product.Pa,
                Qv = 1,
                Uv = 0,
                Mt = (double)mont,
                Mont = mont,
                Profi = Math.Round(pv - product.Pa, 2),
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
        GradientLabel5.Text = "1";
        GradientLabel6.Text = pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel29.Text = product.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        GradientLabel23.Text = pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel30.Text = product.Pa.ToString("0.00", CultureInfo.InvariantCulture);

        RecalculateTotals();
    }

    private void PreviewSelectedLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not PosLine line) return;
        GradientLabel1.Text = line.Nomp;
        GradientLabel5.Text = line.Qv.ToString("0.##", CultureInfo.InvariantCulture);
        GradientLabel6.Text = line.Pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel29.Text = line.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        GradientLabel23.Text = line.Pv.ToString("0.00", CultureInfo.InvariantCulture);
        GradientLabel30.Text = line.Pa.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void RemoveSelectedCartLine()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not PosLine line) return;
        _cart.Remove(line);
        var i = 1;
        foreach (var l in _cart) l.Nbr = i++;
        RecalculateTotals();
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

    private async Task HoldCurrentSlipAsync()
    {
        if (_cart.Count == 0) return;
        await _posRepo.HoldSlipAsync(new PendingSlip
        {
            NmrB = Edit6.Text,
            Poste = "01",
            Occup = $"{_cart.Count} articles ({GetNetPayable():0.00} DA)",
            Nclient = _client.Nclient,
            Typ = "Comptoir"
        });
        SuccessMessageForm.ShowMessage("Ticket mis en attente.", this);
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

        var saved = await _posRepo.CompleteSaleAsync(doc, _cart.ToList(), SessionService.Instance.CurrentUser?.Nom ?? "ADMIN", 1);
        SuccessMessageForm.ShowMessage($"Vente Comptoir N° {saved.Ref} validée ({saved.Mont:0.00} DA).", this);

        ClearCart();
        await RefreshRefAndFavoritesAsync();
        await RefreshRecentSalesAsync();
        barctxt.Focus();
    }

    private void ClearCart()
    {
        _cart.Clear();
        _remiseAmount = 0m;
        GradientLabel1.Text = "------";
        GradientLabel5.Text = "0";
        GradientLabel6.Text = "0.00";
        RecalculateTotals();
    }
}
