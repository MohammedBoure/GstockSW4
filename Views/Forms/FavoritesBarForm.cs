using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class FavoritesBarForm : Form
{
    private readonly PosRepository _posRepo = new();
    private IReadOnlyList<PosFavorite> _favorites = [];

    public FavoritesBarForm()
    {
        InitializeComponent();
        KeyPreview = true;
        Load += async (_, _) => await RefreshAsync();
        Edit1.TextChanged += (_, _) => UpdateBarTitle();
        GradientLabel10.Click += async (_, _) =>
        {
            using var dlg = new FavoritesGridForm();
            dlg.ShowDialog(this);
            await RefreshAsync();
        };
        AdvMetroButton1.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            _favorites = await _posRepo.GetFavoritesAsync();
            UpdateBarTitle();
        }
        catch { }
    }

    private void UpdateBarTitle()
    {
        var q = Edit1.Text.Trim();
        var count = string.IsNullOrEmpty(q)
            ? _favorites.Count
            : _favorites.Count(f => f.Nom.Contains(q, StringComparison.OrdinalIgnoreCase) || f.Btn.Contains(q, StringComparison.OrdinalIgnoreCase));
        GradientLabel10.Text = $"Favoris ({count})";
    }
}
