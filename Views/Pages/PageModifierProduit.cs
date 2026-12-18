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

public partial class PageModifierProduit : UserControl
{
    private readonly ProductRepository _productRepo = new();
    private readonly CatalogRepository _catalogRepo = new();
    private Product? _current;

    public PageModifierProduit()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid5.AutoGenerateColumns = false;
        DBGrid5.BringToFront();
        foreach (DataGridViewColumn col in DBGrid5.Columns)
        {
            if (string.IsNullOrWhiteSpace(col.HeaderText))
                col.Visible = false;
        }

        // Hide read-only summary overlay (Panel59) so edit tabs (edprodp) and bottom action buttons are always visible
        Panel59.Visible = false;
        p9.Resize += (_, _) => LayoutLeftEditPanel();
        this.Resize += (_, _) => LayoutRightGrid();
        LayoutLeftEditPanel();
        LayoutRightGrid();

        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && SessionService.Instance.IsConnected)
                await RefreshPageAsync();
        };

        Edit151.TextChanged += async (_, _) => await RefreshProductsAsync();
        AdvLUEdit153.TextChanged += async (_, _) => await RefreshProductsAsync();

        DBGrid5.SelectionChanged += (_, _) =>
        {
            if (DBGrid5.CurrentRow?.DataBoundItem is Product p)
                LoadProductIntoFields(p);
        };

        AdvMetroButton31.Click += (_, _) =>
        {
            if (_current != null)
                BarcodeListEditorForm.OpenForProduct(_current.Idref, _current.Desi, FindForm());
        };
        AdvMetroButton44.Visible = true;
        AdvMetroButton44.Enabled = true;
        AdvMetroButton44.Click += (_, _) => OpenBarcodePrintForCurrent();
        AdvMetroButton43.Click += (_, _) => OpenBarcodePrintForCurrent();

        AdvGlowButton20.Click += (_, _) => ChoosePhoto();
        AdvGlowButton82.Click += async (_, _) => await SaveCurrentAsync();
        BitBtn6.Click += async (_, _) => await SaveCurrentAsync();
        BitBtn10.Click += async (_, _) => await DeleteCurrentAsync();
        BitBtn34.Click += (_, _) => ClearFields();
    }

    private void LayoutLeftEditPanel()
    {
        int btnY = Math.Max(420, p9.Height - 54);
        int btnH = 46;
        int gap = 6;
        int totalW = Math.Max(300, p9.Width - 12);
        int wEach = (totalW - gap * 2) / 3;

        AdvGlowButton82.Location = new Point(6, btnY);
        AdvGlowButton82.Size = new Size(wEach, btnH);
        BitBtn34.Location = new Point(6 + wEach + gap, btnY);
        BitBtn34.Size = new Size(wEach, btnH);
        BitBtn10.Location = new Point(6 + (wEach + gap) * 2, btnY);
        BitBtn10.Size = new Size(totalW - (wEach + gap) * 2, btnH);
        BitBtn10.Visible = true;
        BitBtn10.BringToFront();

        int availH = Math.Max(260, btnY - edprodp.Top - 8);
        edprodp.Size = new Size(Math.Max(400, p9.Width - 4), availH);
    }

    private void LayoutRightGrid()
    {
        if (DBGrid5.Parent == null) return;
        int rightW = Math.Max(320, DBGrid5.Parent.ClientSize.Width - DBGrid5.Left - 8);
        int rightH = Math.Max(240, DBGrid5.Parent.ClientSize.Height - DBGrid5.Top - 8);
        DBGrid5.Size = new Size(rightW, rightH);
    }

    private void OpenBarcodePrintForCurrent()
    {
        if (_current == null) return;
        using var dlg = new BarcodeTicketPrintForm();
        dlg.LoadProduct(_current);
        dlg.ShowDialog(FindForm());
    }

    private async Task RefreshPageAsync()
    {
        await ReloadCatalogsAsync();
        await RefreshProductsAsync();
    }

    private async Task ReloadCatalogsAsync()
    {
        try
        {
            await FillComboAsync(ComboBox5, CatalogKind.Category);
            await FillComboAsync(ComboBox6, CatalogKind.Family);
            await FillComboAsync(LUCombo10, CatalogKind.Family2);
            await FillComboAsync(LUCombo11, CatalogKind.Group);
            await FillComboAsync(LUCombo7, CatalogKind.Unit);
        }
        catch { }
    }

    private static async Task FillComboAsync(LookupComboBox combo, CatalogKind kind)
    {
        var cur = combo.Text;
        var items = await new CatalogRepository().GetItemsAsync(kind);
        combo.Items.Clear();
        foreach (var it in items) combo.Items.Add(it);
        combo.Text = cur;
    }

    private async Task RefreshProductsAsync()
    {
        try
        {
            var perms = UserPermissionsService.Current;
            foreach (DataGridViewColumn col in DBGrid5.Columns)
            {
                if (string.Equals(col.DataPropertyName, "Pa", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(col.HeaderText?.Trim(), "Achat", StringComparison.OrdinalIgnoreCase))
                {
                    col.Visible = perms.AllowViewProfitAndPurchaseCost;
                }
            }
            var rows = (await _productRepo.GetAllAsync(Edit151.Text, AdvLUEdit153.Text)).ToList();
            DBGrid5.DataSource = rows;
            if (rows.Count > 0)
                LoadProductIntoFields(rows[0]);
            else
                ClearFields();
        }
        catch { }
    }

    private void LoadProductIntoFields(Product p)
    {
        _current = p;
        var perms = UserPermissionsService.Current;
        AdvGlowButton82.Enabled = true;
        BitBtn34.Enabled = true;
        BitBtn6.Enabled = perms.AllowDeleteDocuments;
        BitBtn10.Enabled = true;
        BitBtn10.Visible = true;
        Edit150.Text = p.Idref;
        Edit150.ReadOnly = true;
        AdvLUEdit25.Text = p.Barcod;
        AdvLUEdit46.Text = p.Refa;
        Edit10.Text = p.Desi;
        ComboBox5.Text = p.Typ;
        ComboBox6.Text = p.Mar;
        LUCombo10.Text = p.Fam2;
        LUCombo11.Text = p.Grou;
        LUCombo7.Text = p.Mesu;

        Edit11.UseSystemPasswordChar = !perms.AllowViewProfitAndPurchaseCost;
        Edit11.ReadOnly = !perms.AllowViewProfitAndPurchaseCost;
        Edit11.Text = p.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        Edit69.Text = p.Pu.ToString("0.00", CultureInfo.InvariantCulture);
        Edit136.Text = p.Pch.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit58.Text = p.Ps.ToString("0.00", CultureInfo.InvariantCulture);
        Edit12.Text = p.Ptv.ToString("0.00", CultureInfo.InvariantCulture);

        Edit19.Text = p.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        Edit144.Text = p.U.ToString("0.##", CultureInfo.InvariantCulture);
        Edit20.Text = p.Qu.ToString(CultureInfo.InvariantCulture);
        Edit79.Text = p.Alert.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit47.Text = p.Mc.ToString("0.##", CultureInfo.InvariantCulture);

        ToggleSwitch27.Checked = IsFlagTrue(p.Disp);
        ToggleSwitch32.Checked = IsFlagTrue(p.Minus);
        ToggleSwitch33.Checked = IsFlagTrue(p.Destocker);
        ToggleSwitch39.Checked = IsFlagTrue(p.Exp);
        if (p.Datexp.HasValue)
            DateTimePicker7.Value = p.Datexp.Value;

        if (!string.IsNullOrWhiteSpace(p.Pat) && File.Exists(p.Pat))
        {
            try
            {
                using var ms = new MemoryStream(File.ReadAllBytes(p.Pat));
                using var tmp = Image.FromStream(ms);
                Image31.Image = new Bitmap(tmp);
            }
            catch { Image31.Image = null; }
        }
        else
        {
            Image31.Image = null;
        }
    }

    private void ChoosePhoto()
    {
        if (_current == null) return;
        using var ofd = new OpenFileDialog { Title = "Photo du produit", Filter = "Images|*.png;*.jpg;*.jpeg;*.bmp" };
        if (ofd.ShowDialog(FindForm()) == DialogResult.OK)
        {
            _current.Pat = ofd.FileName;
            try
            {
                using var ms = new MemoryStream(File.ReadAllBytes(ofd.FileName));
                using var tmp = Image.FromStream(ms);
                Image31.Image = new Bitmap(tmp);
            }
            catch { }
        }
    }

    private async Task SaveCurrentAsync()
    {
        if (_current == null) return;
        var desi = Edit10.Text.Trim();
        if (string.IsNullOrEmpty(desi))
        {
            MessageBox.Show("La désignation est obligatoire.", "Modifier Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        _current.Barcod = AdvLUEdit25.Text.Trim();
        _current.Refa = AdvLUEdit46.Text.Trim();
        _current.Desi = desi;
        _current.Typ = ComboBox5.Text.Trim();
        _current.Mar = ComboBox6.Text.Trim();
        _current.Fam2 = LUCombo10.Text.Trim();
        _current.Grou = LUCombo11.Text.Trim();
        _current.Mesu = string.IsNullOrWhiteSpace(LUCombo7.Text) ? "Pcs" : LUCombo7.Text.Trim();
        _current.Pa = ParseDec(Edit11.Text);
        _current.Pu = ParseDec(Edit69.Text);
        _current.Pch = ParseDec(Edit136.Text);
        _current.Ps = ParseDec(AdvLUEdit58.Text);
        _current.Ptv = ParseDec(Edit12.Text);
        _current.Qt = ParseDbl(Edit19.Text);
        _current.U = ParseDbl(Edit144.Text);
        _current.Qu = (short)Math.Max(1, (int)ParseDbl(Edit20.Text, 1));
        _current.Alert = ParseDbl(Edit79.Text, 1);
        _current.Mc = ParseDbl(AdvLUEdit47.Text);
        _current.Disp = ToggleSwitch27.Checked ? "1" : "0";
        _current.Minus = ToggleSwitch32.Checked ? "1" : "0";
        _current.Destocker = ToggleSwitch33.Checked ? "1" : "0";
        _current.Exp = ToggleSwitch39.Checked ? "1" : "0";
        _current.Datexp = ToggleSwitch39.Checked ? DateTimePicker7.Value.Date : null;

        await _productRepo.UpdateAsync(_current, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage("Produit modifié avec succès.", FindForm());
        await RefreshProductsAsync();
    }

    private async Task DeleteCurrentAsync()
    {
        if (_current == null) return;
        if (QuestionMessageForm.Ask($"Voulez-vous supprimer le produit '{_current.Desi}' ?", FindForm()) != DialogResult.Yes)
            return;

        await _productRepo.DeleteAsync(_current.Idref, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        ClearFields();
        await RefreshProductsAsync();
    }

    private void ClearFields()
    {
        _current = null;
        AdvGlowButton82.Enabled = false;
        BitBtn34.Enabled = false;
        BitBtn6.Enabled = false;
        BitBtn10.Enabled = false;
        Edit150.Text = string.Empty;
        AdvLUEdit25.Text = string.Empty;
        AdvLUEdit46.Text = string.Empty;
        Edit10.Text = string.Empty;
        Edit11.Text = "0.00";
        Edit69.Text = "0.00";
        Edit136.Text = "0.00";
        AdvLUEdit58.Text = "0.00";
        Edit12.Text = "0.00";
        Edit19.Text = "0";
        Edit144.Text = "0";
        Edit20.Text = "1";
        Edit79.Text = "1";
        AdvLUEdit47.Text = "0";
        Image31.Image = null;
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;

    private static bool IsFlagTrue(string? value)
    {
        var v = (value ?? string.Empty).Trim().ToUpperInvariant();
        return v is "1" or "O" or "OUI" or "Y" or "YES" or "TRUE";
    }
}
