using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageModifierChargement : UserControl
{
    private readonly TruckLoadingRepository _loadingRepo = new();
    private readonly BindingList<TruckChargeLine> _lines = [];
    private TruckLoadingDocument? _current;

    public PageModifierChargement()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid18.AutoGenerateColumns = false;
        DBGrid10.AutoGenerateColumns = false;
        DBGrid10.DataSource = _lines;
        ShowLoadingsGrid();

        Load += async (_, _) => await RefreshLoadingsAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshLoadingsAsync();
        };

        AdvLUEdit38.TextChanged += async (_, _) => await RefreshLoadingsAsync();
        AdvLUEdit144.TextChanged += async (_, _) => await RefreshLoadingsAsync();

        DBGrid18.SelectionChanged += async (_, _) => await PreviewSelectedLoadingAsync();
        DBGrid18.DoubleClick += async (_, _) => await OpenSelectedLoadingAsync();
        DBGrid10.SelectionChanged += (_, _) => LoadSelectedLineIntoEditor();

        BitBtn7.Click += async (_, _) => await PickLoadingAsync();
        AdvGlowButton68.Click += (_, _) => AddProductFromPicker();
        AdvGlowButton125.Click += (_, _) => UpdateSelectedLine();
        AdvGlowButton67.Click += (_, _) => DeleteSelectedLine();

        AdvGlowButton23.Click += async (_, _) => await SaveChangesAsync();
        BitBtn14.Click += async (_, _) => await SaveChangesAsync();
        AdvGlowButton22.Click += (_, _) => ShowLoadingsGrid();
    }

    private void ShowLoadingsGrid()
    {
        DBGrid10.Visible = false;
        DBGrid18.Visible = true;
        DBGrid18.BringToFront();
    }

    private void ShowLinesGrid()
    {
        DBGrid10.Visible = true;
        DBGrid10.BringToFront();
    }

    private async Task RefreshLoadingsAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(AdvLUEdit38.Text) ? AdvLUEdit38.Text : AdvLUEdit144.Text;
            DBGrid18.DataSource = (await _loadingRepo.GetLoadingsAsync(q)).ToList();
        }
        catch { }
    }

    private async Task PickLoadingAsync()
    {
        using var dlg = new LoadingSlipListForm();
        if (dlg.ShowDialog(FindForm()) == DialogResult.OK && dlg.SelectedLoading != null)
        {
            await LoadDocumentAsync(dlg.SelectedLoading.NmrFc, switchToLines: true);
        }
    }

    private async Task PreviewSelectedLoadingAsync()
    {
        if (DBGrid18.CurrentRow?.DataBoundItem is not TruckLoadingDocument doc) return;
        await LoadDocumentAsync(doc.NmrFc, switchToLines: false);
    }

    private async Task OpenSelectedLoadingAsync()
    {
        if (DBGrid18.CurrentRow?.DataBoundItem is not TruckLoadingDocument doc) return;
        await LoadDocumentAsync(doc.NmrFc, switchToLines: true);
    }

    private async Task LoadDocumentAsync(string nmrFc, bool switchToLines)
    {
        _current = await _loadingRepo.GetLoadingByNumberAsync(nmrFc);
        if (_current == null) return;

        var lines = await _loadingRepo.GetChargeLinesAsync(nmrFc);
        _lines.Clear();
        foreach (var l in lines) _lines.Add(l);

        AdvLUEdit30.Text = _current.Ref;
        DateTimePicker6.Value = _current.DateFc == default ? DateTime.Today : _current.DateFc;
        GradientLabel372.Text = _current.Driver;
        GradientLabel669.Text = _current.Seller;
        AdvLUEdit34.Text = _current.Mont.ToString("0.00", CultureInfo.InvariantCulture);

        AdvLUEdit140.Text = _current.Nom;
        AdvLUEdit33.Text = _current.NomE;
        AdvLUEdit32.Text = _current.DateE?.ToString("dd/MM/yyyy") ?? string.Empty;
        AdvLUEdit31.Text = _current.TimE;
        AdvLUEdit142.Text = _lines.Count.ToString(CultureInfo.InvariantCulture);

        if (switchToLines) ShowLinesGrid();
    }

    private void LoadSelectedLineIntoEditor()
    {
        if (DBGrid10.CurrentRow?.DataBoundItem is not TruckChargeLine l) return;
        GradientLabel381.Text = l.Nompc;
        Edit154.Text = l.Idref;
        AdvLUEdit35.Text = l.Qc.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit36.Text = l.Uc.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit37.Text = l.Pc.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void AddProductFromPicker()
    {
        if (_current == null) return;
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.SelectedProduct == null) return;
        var p = dlg.SelectedProduct;
        var pc = p.Pch > 0 ? p.Pch : p.Pu;
        var mont = StockHelper.ComputeLineAmount(pc, 1, 0, p.Qu);
        _lines.Add(new TruckChargeLine
        {
            Nbrc = _lines.Count + 1,
            NmrFc = _current.NmrFc,
            Idref = p.Idref,
            Nompc = p.Desi,
            Pc = pc,
            Pa = p.Pa,
            Qc = 1,
            Uc = 0,
            Mt = (double)mont,
            Montc = mont,
            Dat = DateTimePicker6.Value.Date
        });
        RecalculateTotal();
    }

    private void UpdateSelectedLine()
    {
        if (DBGrid10.CurrentRow?.DataBoundItem is not TruckChargeLine l) return;
        l.Qc = ParseDbl(AdvLUEdit35.Text, 1);
        l.Uc = ParseDbl(AdvLUEdit36.Text);
        l.Pc = ParseDec(AdvLUEdit37.Text);
        var mont = StockHelper.ComputeLineAmount(l.Pc, l.Qc, l.Uc, 1);
        l.Montc = mont;
        l.Mt = (double)mont;
        DBGrid10.Refresh();
        RecalculateTotal();
    }

    private void DeleteSelectedLine()
    {
        if (DBGrid10.CurrentRow?.DataBoundItem is not TruckChargeLine l) return;
        _lines.Remove(l);
        var i = 1;
        foreach (var line in _lines) line.Nbrc = i++;
        RecalculateTotal();
    }

    private void RecalculateTotal()
    {
        AdvLUEdit34.Text = _lines.Sum(x => x.Montc).ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit142.Text = _lines.Count.ToString(CultureInfo.InvariantCulture);
    }

    private async Task SaveChangesAsync()
    {
        if (_current == null) return;
        _current.DateFc = DateTimePicker6.Value.Date;
        await _loadingRepo.UpdateLoadingAsync(_current, _lines.ToList(), SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage("Bon de chargement modifié avec succès.", FindForm());
        ShowLoadingsGrid();
        await RefreshLoadingsAsync();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
