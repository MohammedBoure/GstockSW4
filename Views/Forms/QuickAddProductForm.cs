using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class QuickAddProductForm : Form
{
    private readonly ProductRepository _repo = new();
    private Product? _editing;

    public Product? SavedProduct { get; private set; }

    public QuickAddProductForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadForEdit(Product product)
    {
        _editing = product;
        Edit149.Text = product.Idref;
        Edit149.ReadOnly = true;
        AdvLUEdit23.Text = product.Barcod;
        Edit13.Text = product.Desi;
        Edit14.Text = product.Pa.ToString("0.00", CultureInfo.InvariantCulture);
        Edit67.Text = product.Pu.ToString("0.00", CultureInfo.InvariantCulture);
        Edit135.Text = product.Pch.ToString("0.00", CultureInfo.InvariantCulture);
        Edit16.Text = product.Qt.ToString("0.##", CultureInfo.InvariantCulture);
        Edit143.Text = product.U.ToString("0.##", CultureInfo.InvariantCulture);
        Edit15.Text = product.Qu.ToString(CultureInfo.InvariantCulture);
        AdvGlowButton81.Visible = false;
        BitBtn2.Visible = true;
        BitBtn2.BringToFront();
    }

    private void WireEvents()
    {
        Load += async (_, _) =>
        {
            if (_editing == null)
            {
                AdvGlowButton81.Visible = true;
                BitBtn2.Visible = false;
                var (_, nextRef) = await _repo.GetNextIdpAndRefAsync();
                if (string.IsNullOrWhiteSpace(Edit149.Text))
                    Edit149.Text = nextRef;
            }
        };

        AdvMetroButton53.Click += async (_, _) =>
        {
            if (_editing != null) return;
            var (_, nextRef) = await _repo.GetNextIdpAndRefAsync();
            Edit149.Text = nextRef;
        };

        AdvMetroButton54.Click += (_, _) =>
        {
            AdvLUEdit23.Text = string.IsNullOrWhiteSpace(Edit149.Text) ? DateTime.Now.ToString("yyMMddHHmm") : Edit149.Text;
        };

        AdvGlowButton81.Click += async (_, _) => await SaveAsync();
        BitBtn2.Click += async (_, _) => await SaveAsync();
        BitBtn26.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
    }

    private async Task SaveAsync()
    {
        var desi = Edit13.Text.Trim();
        var idref = Edit149.Text.Trim();
        if (string.IsNullOrEmpty(desi) || string.IsNullOrEmpty(idref))
        {
            MessageBox.Show("La référence et la désignation sont obligatoires.", "Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var op = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN";
        if (_editing == null)
        {
            if (await _repo.ReferenceExistsAsync(idref))
            {
                MessageBox.Show("Cette référence existe déjà.", "Produit", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var p = new Product
            {
                Idref = idref,
                Barcod = AdvLUEdit23.Text.Trim(),
                Desi = desi,
                Pa = ParseDec(Edit14.Text),
                Pu = ParseDec(Edit67.Text),
                Pch = ParseDec(Edit135.Text),
                Qt = ParseDbl(Edit16.Text),
                U = ParseDbl(Edit143.Text),
                Qu = (short)Math.Max(1, (int)ParseDbl(Edit15.Text, 1))
            };
            await _repo.AddAsync(p, op);
            SavedProduct = p;
            SuccessMessageForm.ShowMessage("Produit ajouté avec succès.", this);
        }
        else
        {
            _editing.Barcod = AdvLUEdit23.Text.Trim();
            _editing.Desi = desi;
            _editing.Pa = ParseDec(Edit14.Text);
            _editing.Pu = ParseDec(Edit67.Text);
            _editing.Pch = ParseDec(Edit135.Text);
            _editing.Qt = ParseDbl(Edit16.Text);
            _editing.U = ParseDbl(Edit143.Text);
            _editing.Qu = (short)Math.Max(1, (int)ParseDbl(Edit15.Text, 1));
            await _repo.UpdateAsync(_editing, op);
            SavedProduct = _editing;
            SuccessMessageForm.ShowMessage("Produit modifié avec succès.", this);
        }

        DialogResult = DialogResult.OK;
        Close();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
