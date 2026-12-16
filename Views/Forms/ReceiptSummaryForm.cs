using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class ReceiptSummaryForm : Form
{
    private readonly PosRepository _posRepo = new();
    private DateTime? _from = DateTime.Today;
    private DateTime? _to = DateTime.Today;
    private IReadOnlyList<PosDocument> _all = [];
    private IReadOnlyList<PosLine> _selectedLines = [];

    public ReceiptSummaryForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBAdvGrid1.AutoGenerateColumns = false;
        DBGrid4.AutoGenerateColumns = false;
        DatePicker1.Value = DateTime.Today;
        DatePicker2.Value = DateTime.Today;

        Load += async (_, _) => await RefreshAsync();
        Edit38.TextChanged += (_, _) => ApplyFilter();
        AdvLUEdit9.TextChanged += (_, _) => ApplyFilter();

        AdvGlowButton3.Click += async (_, _) => { _from = DateTime.Today; _to = DateTime.Today; await RefreshAsync(); };
        AdvGlowButton4.Click += async (_, _) => { _from = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); _to = DateTime.Today; await RefreshAsync(); };
        AdvGlowButton5.Click += async (_, _) => { _from = DatePicker1.Value.Date; _to = DatePicker2.Value.Date; await RefreshAsync(); };

        DBAdvGrid1.SelectionChanged += async (_, _) => await LoadSelectedReceiptAsync();
        AdvGlowButton1.Click += (_, _) => PrintSelectedReceipt();
        AdvGlowButton81.Click += async (_, _) => await DeleteSelectedReceiptAsync();
        AdvGlowButton2.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var list = new List<PosDocument>();
            var start = (_from ?? DateTime.Today).Date;
            var end = (_to ?? DateTime.Today).Date;
            if (start == end)
            {
                list.AddRange(await _posRepo.GetRecentSalesAsync(start, 1));
            }
            else
            {
                var all = await _posRepo.GetRecentSalesAsync(null, 1);
                list.AddRange(all.Where(x => x.DateF.Date >= start && x.DateF.Date <= end));
            }

            _all = list;
            ApplyFilter();
        }
        catch { }
    }

    private void ApplyFilter()
    {
        var q = (!string.IsNullOrWhiteSpace(Edit38.Text) ? Edit38.Text : AdvLUEdit9.Text).Trim();
        var filtered = string.IsNullOrEmpty(q)
            ? _all
            : _all.Where(x => x.Ref.Contains(q, StringComparison.OrdinalIgnoreCase)
                           || x.Raison.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        DBAdvGrid1.DataSource = filtered.ToList();
    }

    private async Task LoadSelectedReceiptAsync()
    {
        if (DBAdvGrid1.CurrentRow?.DataBoundItem is not PosDocument doc) return;
        try
        {
            _selectedLines = await _posRepo.GetLinesAsync(doc.NmrF, 1);
            DBGrid4.DataSource = _selectedLines.ToList();
            AdvLUEdit5.Text = doc.Nom;
            AdvLUEdit1.Text = "01";
            AdvLUEdit3.Text = doc.Raison;
            AdvLUEdit4.Text = _selectedLines.Count.ToString(CultureInfo.InvariantCulture);
            AdvLUEdit6.Text = doc.Nom;
            AdvLUEdit7.Text = doc.DateF.ToString("dd/MM/yyyy");
            AdvLUEdit8.Text = doc.Tim;
        }
        catch { }
    }

    private void PrintSelectedReceipt()
    {
        if (DBAdvGrid1.CurrentRow?.DataBoundItem is not PosDocument doc) return;
        PrintService.PrintPosReceipt(doc, _selectedLines, this);
    }

    private async Task DeleteSelectedReceiptAsync()
    {
        if (DBAdvGrid1.CurrentRow?.DataBoundItem is not PosDocument doc) return;
        if (QuestionMessageForm.Ask($"Supprimer le bon comptoir N° {doc.Ref} ?", this) != DialogResult.Yes)
            return;

        await _posRepo.DeleteSaleAsync(doc.NmrF, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN", 1);
        await RefreshAsync();
    }
}
