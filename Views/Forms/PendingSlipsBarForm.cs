using System.Windows.Forms;
using GStockSW4.Data;

namespace GStockSW4.Views.Forms;

public partial class PendingSlipsBarForm : Form
{
    private readonly PosRepository _posRepo = new();

    public PendingSlipsBarForm()
    {
        InitializeComponent();
        KeyPreview = true;
        Load += async (_, _) => await UpdateCountAsync();
        GradientLabel5.Click += async (_, _) =>
        {
            using var dlg = new PendingListForm();
            dlg.ShowDialog(this);
            await UpdateCountAsync();
        };
        AdvMetroButton1.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task UpdateCountAsync()
    {
        try
        {
            var slips = await _posRepo.GetPendingSlipsAsync();
            GradientLabel5.Text = $"    Bons en attente : {slips.Count}    ";
        }
        catch { }
    }
}
