using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class PendingListForm : Form
{
    public sealed class PendingDisplayRow
    {
        public PendingSlip Slip { get; }
        public string Raison => string.IsNullOrWhiteSpace(Slip.Occup)
            ? $"Bon {Slip.NmrB} ({Slip.Nclient})"
            : $"{Slip.NmrB} - {Slip.Occup}";
        public PendingDisplayRow(PendingSlip slip) => Slip = slip;
    }

    private readonly PosRepository _posRepo = new();
    public PendingSlip? SelectedSlip { get; private set; }

    public PendingListForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        dbgrd1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        Edit38.TextChanged += async (_, _) => await RefreshAsync();
        AdvLUEdit110.TextChanged += async (_, _) => await RefreshAsync();
        AdvMetroButton22.Click += async (_, _) => await RefreshAsync();
        dbgrd1.DoubleClick += (_, _) => SelectAndClose();
        BitBtn3.Click += (_, _) => SelectAndClose();
        AdvMetroButton1.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var q = (!string.IsNullOrWhiteSpace(Edit38.Text) ? Edit38.Text : AdvLUEdit110.Text).Trim();
            var slips = await _posRepo.GetPendingSlipsAsync();
            var rows = slips.Select(s => new PendingDisplayRow(s));
            if (!string.IsNullOrEmpty(q))
                rows = rows.Where(r => r.Raison.Contains(q, StringComparison.OrdinalIgnoreCase));
            dbgrd1.DataSource = rows.ToList();
        }
        catch { }
    }

    private void SelectAndClose()
    {
        if (dbgrd1.CurrentRow?.DataBoundItem is not PendingDisplayRow row) return;
        SelectedSlip = row.Slip;
        DialogResult = DialogResult.OK;
        Close();
    }
}
