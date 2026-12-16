using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;

namespace GStockSW4.Views.Forms;

public partial class SoldProductsSummaryForm : Form
{
    private readonly StatisticsRepository _repo = new();

    public SoldProductsSummaryForm()
    {
        InitializeComponent();
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        Load += async (_, _) => await LoadAsync();
        AdvShapeButton4.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task LoadAsync()
    {
        try
        {
            var lines = await _repo.GetSoldLinesAsync();
            DBGrid4.DataSource = lines.ToList();
            AdvLUEdit101.Text = lines.Sum(l => l.Uni).ToString("0.##", CultureInfo.InvariantCulture);
            AdvLUEdit102.Text = lines.Count.ToString(CultureInfo.InvariantCulture);
            AdvLUEdit103.Text = lines.Sum(l => l.Mont).ToString("0.00", CultureInfo.InvariantCulture);
        }
        catch { }
    }
}
