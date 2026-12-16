using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class FavoritesGridForm : Form
{
    private readonly PosRepository _posRepo = new();
    private readonly ProductRepository _prodRepo = new();
    private GlowButton[] _favButtons = [];

    public Product? SelectedProduct { get; private set; }

    public FavoritesGridForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        _favButtons =
        [
            fav1, fav2, fav3, fav4, fav5, fav6, fav7, fav8,
            fav9, fav10, fav11, fav12, fav13, fav14, fav15, fav16
        ];

        Load += async (_, _) => await RefreshAsync();
        foreach (var btn in _favButtons)
        {
            btn.Click += async (_, _) => await AssignOrPickFavoriteAsync(btn);
        }

        BitBtn22.Click += async (_, _) => await AssignFirstFreeSlotAsync();
        AdvMetroButton1.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var favs = await _posRepo.GetFavoritesAsync();
            DBGrid4.DataSource = favs.ToList();
            foreach (var f in favs)
            {
                var btn = _favButtons.FirstOrDefault(b => b.Name.Equals(f.Btn, StringComparison.OrdinalIgnoreCase));
                if (btn != null && !string.IsNullOrWhiteSpace(f.Nom))
                    btn.Text = f.Nom;
            }
        }
        catch { }
    }

    private async Task AssignOrPickFavoriteAsync(GlowButton btn)
    {
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(this) == DialogResult.OK && dlg.SelectedProduct != null)
        {
            await _posRepo.SaveFavoriteAsync(btn.Name, dlg.SelectedProduct.Idref);
            btn.Text = dlg.SelectedProduct.Desi.Length > 14 ? dlg.SelectedProduct.Desi[..14] : dlg.SelectedProduct.Desi;
            SelectedProduct = dlg.SelectedProduct;
            await RefreshAsync();
        }
        else if (!btn.Text.StartsWith("FAV", StringComparison.OrdinalIgnoreCase))
        {
            SelectedProduct = await _prodRepo.GetByRefAsync(btn.Text);
            if (SelectedProduct != null)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }
    }

    private async Task AssignFirstFreeSlotAsync()
    {
        var slot = _favButtons.FirstOrDefault(b => b.Text.StartsWith("FAV", StringComparison.OrdinalIgnoreCase)) ?? _favButtons[0];
        await AssignOrPickFavoriteAsync(slot);
    }
}
