using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Pages;

public partial class PageMagasin : UserControl
{
    private readonly ProductRepository _repo = new();
    private IReadOnlyList<Product> _all = [];
    private decimal _totalAchat;
    private int _filterMode; // 0=All, 1=Pa>Pu, 2=Pa>Pch, 3=Pu>Pch

    public PageMagasin()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBAdvGrid2.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshAsync();
        };

        AdvLUEdit104.TextChanged += (_, _) => ApplyFilter();
        AdvLUEdit200.TextChanged += (_, _) => ApplyFilter();
        AdvLUEdit201.TextChanged += (_, _) => ApplyFilter();
        AdvLUEdit202.TextChanged += (_, _) => ApplyFilter();
        Edit44.TextChanged += (_, _) => ApplyFilter();
        Edit54.TextChanged += (_, _) => ApplyFilter();

        AdvGlowButton145.Click += (_, _) => { _filterMode = 0; ApplyFilter(); };
        AdvGlowButton146.Click += (_, _) => { _filterMode = 1; ApplyFilter(); };
        AdvGlowButton147.Click += (_, _) => { _filterMode = 2; ApplyFilter(); };
        AdvGlowButton148.Click += (_, _) => { _filterMode = 3; ApplyFilter(); };

        AdvGlowButton149.Click += (_, _) => CalculateZakat();
        AdvLUEdit199.TextChanged += (_, _) => CalculateZakat();
    }

    private async Task RefreshAsync()
    {
        try
        {
            _all = await _repo.GetAllAsync();
            var val = await _repo.GetStockValuationAsync();
            _totalAchat = val.TotalAchat;

            AdvLUEdit101.Text = val.TotalAchat.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit6.Text = val.TotalGros.ToString("0.00", CultureInfo.InvariantCulture);
            AdvLUEdit102.Text = val.TotalDetail.ToString("0.00", CultureInfo.InvariantCulture);

            GradientLabel482.Text = _all.Count.ToString(CultureInfo.InvariantCulture);
            GradientLabel485.Text = _all.Count(p => p.Pa > p.Pu && p.Pu > 0).ToString(CultureInfo.InvariantCulture);
            GradientLabel488.Text = _all.Count(p => p.Pa > p.Pch && p.Pch > 0).ToString(CultureInfo.InvariantCulture);
            GradientLabel491.Text = _all.Count(p => p.Pu > p.Pch && p.Pch > 0).ToString(CultureInfo.InvariantCulture);

            ApplyFilter();
            CalculateZakat();
        }
        catch { }
    }

    private void ApplyFilter()
    {
        var query = (!string.IsNullOrWhiteSpace(AdvLUEdit104.Text) ? AdvLUEdit104.Text
                   : !string.IsNullOrWhiteSpace(AdvLUEdit200.Text) ? AdvLUEdit200.Text
                   : !string.IsNullOrWhiteSpace(AdvLUEdit201.Text) ? AdvLUEdit201.Text
                   : !string.IsNullOrWhiteSpace(AdvLUEdit202.Text) ? AdvLUEdit202.Text
                   : !string.IsNullOrWhiteSpace(Edit44.Text) ? Edit44.Text
                   : Edit54.Text).Trim();

        IEnumerable<Product> items = _all;
        items = _filterMode switch
        {
            1 => items.Where(p => p.Pa > p.Pu && p.Pu > 0),
            2 => items.Where(p => p.Pa > p.Pch && p.Pch > 0),
            3 => items.Where(p => p.Pu > p.Pch && p.Pch > 0),
            _ => items
        };

        if (!string.IsNullOrEmpty(query))
        {
            items = items.Where(p =>
                p.Desi.Contains(query, StringComparison.OrdinalIgnoreCase)
                || p.Idref.Contains(query, StringComparison.OrdinalIgnoreCase)
                || p.Barcod.Contains(query, StringComparison.OrdinalIgnoreCase));
        }

        DBAdvGrid2.DataSource = items.ToList();
    }

    private void CalculateZakat()
    {
        var debts = decimal.TryParse(AdvLUEdit199.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var d) ? Math.Max(0m, d) : 0m;
        var baseAmt = Math.Max(0m, _totalAchat - debts);
        var zakat = Math.Round(baseAmt * 0.025m, 2);
        AdvLUEdit103.Text = zakat.ToString("0.00", CultureInfo.InvariantCulture);
    }
}
