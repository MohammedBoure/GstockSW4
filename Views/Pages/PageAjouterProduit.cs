using System.Drawing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageAjouterProduit : UserControl
{
    private readonly ProductRepository _productRepo = new();
    private readonly CatalogRepository _catalogRepo = new();
    private string _photoPath = string.Empty;

    public PageAjouterProduit()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid2.AutoGenerateColumns = false;
        DBGrid2.BringToFront();
        ToggleSwitch26.Checked = true;
        ToggleSwitch31.Checked = true;

        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && SessionService.Instance.IsConnected)
                await RefreshPageAsync();
        };

        Edit156.TextChanged += async (_, _) => await RefreshProductsAsync();
        AdvLUEdit158.TextChanged += async (_, _) => await RefreshProductsAsync();

        // Catalog management '+' buttons
        AdvGlowButton18.Click += async (_, _) => await OpenCatalogAndReloadAsync(CatalogKind.Category);
        AdvGlowButton19.Click += async (_, _) => await OpenCatalogAndReloadAsync(CatalogKind.Family);
        AdvGlowButton128.Click += async (_, _) => await OpenCatalogAndReloadAsync(CatalogKind.Family2);
        AdvGlowButton129.Click += async (_, _) => await OpenCatalogAndReloadAsync(CatalogKind.Group);
        AdvGlowButton100.Click += async (_, _) => await OpenCatalogAndReloadAsync(CatalogKind.Unit);

        AdvMetroButton53.Click += async (_, _) => await AssignNextRefAsync();
        AdvMetroButton54.Click += (_, _) =>
        {
            var prefix = SessionService.Instance.Settings?.Cbcode;
            AdvLUEdit23.Text = BarcodeRenderer.GenerateEan13(prefix, Edit149.Text);
        };

        AdvGlowButton17.Click += (_, _) => ChoosePhoto();
        AdvGlowButton81.Click += async (_, _) => await SaveProductAsync(resetAfter: true);
        BitBtn4.Click += async (_, _) => await SaveProductAsync(resetAfter: false);
        BitBtn26.Click += async (_, _) => await ResetFormAsync();
    }

    private async Task RefreshPageAsync()
    {
        await ReloadCatalogsAsync();
        await RefreshProductsAsync();
        if (string.IsNullOrWhiteSpace(Edit149.Text))
            await AssignNextRefAsync();
    }

    private async Task OpenCatalogAndReloadAsync(CatalogKind kind)
    {
        UnitManagementForm.OpenCatalog(kind, FindForm());
        await ReloadCatalogsAsync();
    }

    private async Task ReloadCatalogsAsync()
    {
        try
        {
            await FillComboAsync(ComboBox1, CatalogKind.Category);
            await FillComboAsync(ComboBox2, CatalogKind.Family);
            await FillComboAsync(LUCombo1, CatalogKind.Family2);
            await FillComboAsync(LUCombo9, CatalogKind.Group);
            await FillComboAsync(LUCombo6, CatalogKind.Unit);
        }
        catch
        {
            // Ignore transient reload issues
        }
    }

    private async Task FillComboAsync(LookupComboBox combo, CatalogKind kind)
    {
        var current = combo.Text;
        var items = await _catalogRepo.GetItemsAsync(kind);
        combo.Items.Clear();
        foreach (var it in items) combo.Items.Add(it);
        combo.Text = current;
    }

    private async Task RefreshProductsAsync()
    {
        try
        {
            var rows = await _productRepo.GetAllAsync(Edit156.Text, AdvLUEdit158.Text);
            DBGrid2.DataSource = rows.ToList();
        }
        catch
        {
            // Ignore grid load errors when offline
        }
    }

    private async Task AssignNextRefAsync()
    {
        try
        {
            var (_, nextRef) = await _productRepo.GetNextIdpAndRefAsync();
            Edit149.Text = nextRef;
        }
        catch { }
    }

    private void ChoosePhoto()
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Photo du produit",
            Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp"
        };
        if (ofd.ShowDialog(FindForm()) == DialogResult.OK)
        {
            _photoPath = ofd.FileName;
            try
            {
                using var ms = new MemoryStream(File.ReadAllBytes(_photoPath));
                using var tmp = Image.FromStream(ms);
                Image2.Image = new Bitmap(tmp);
            }
            catch { }
        }
    }

    private async Task SaveProductAsync(bool resetAfter)
    {
        var idref = Edit149.Text.Trim();
        var desi = Edit13.Text.Trim();
        if (string.IsNullOrEmpty(idref) || string.IsNullOrEmpty(desi))
        {
            MessageBox.Show("La référence et la désignation sont obligatoires.", "Ajouter Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (await _productRepo.ReferenceExistsAsync(idref))
        {
            MessageBox.Show("Cette référence existe déjà.", "Ajouter Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var product = new Product
        {
            Idref = idref,
            Barcod = AdvLUEdit23.Text.Trim(),
            Refa = AdvLUEdit40.Text.Trim(),
            Desi = desi,
            Typ = ComboBox1.Text.Trim(),
            Mar = ComboBox2.Text.Trim(),
            Fam2 = LUCombo1.Text.Trim(),
            Grou = LUCombo9.Text.Trim(),
            Mesu = string.IsNullOrWhiteSpace(LUCombo6.Text) ? "Pcs" : LUCombo6.Text.Trim(),
            Pa = ParseDec(Edit14.Text),
            Pu = ParseDec(Edit67.Text),
            Pch = ParseDec(Edit135.Text),
            Ps = ParseDec(AdvLUEdit57.Text),
            Ptv = ParseDec(Edit17.Text),
            Qt = ParseDbl(Edit16.Text),
            U = ParseDbl(Edit143.Text),
            Qu = (short)Math.Max(1, (int)ParseDbl(Edit15.Text, 1)),
            Alert = ParseDbl(Edit78.Text, 1),
            Mc = ParseDbl(AdvLUEdit41.Text),
            Disp = ToggleSwitch26.Checked ? "1" : "0",
            Minus = ToggleSwitch30.Checked ? "1" : "0",
            Destocker = ToggleSwitch31.Checked ? "1" : "0",
            Exp = ToggleSwitch36.Checked ? "1" : "0",
            Datexp = ToggleSwitch36.Checked ? DateTimePicker10.Value.Date : null,
            Pat = _photoPath
        };

        await _productRepo.AddAsync(product, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage("Produit ajouté avec succès.", FindForm());
        await RefreshProductsAsync();
        if (resetAfter)
            await ResetFormAsync();
    }

    private async Task ResetFormAsync()
    {
        Edit13.Text = string.Empty;
        AdvLUEdit23.Text = string.Empty;
        AdvLUEdit40.Text = string.Empty;
        Edit14.Text = "0.00";
        Edit67.Text = "0.00";
        Edit135.Text = "0.00";
        AdvLUEdit57.Text = "0.00";
        Edit17.Text = "0.00";
        Edit16.Text = "0";
        Edit143.Text = "0";
        Edit15.Text = "1";
        Edit78.Text = "1";
        AdvLUEdit41.Text = "0";
        ToggleSwitch26.Checked = true;
        ToggleSwitch31.Checked = true;
        _photoPath = string.Empty;
        Image2.Image = null;
        await AssignNextRefAsync();
        Edit13.Focus();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
