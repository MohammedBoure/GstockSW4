using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageModifierAchat : UserControl
{
    private readonly PurchaseRepository _purchaseRepo = new();
    private readonly BindingList<PurchaseLine> _lines = [];
    private PurchaseDocument? _currentDoc;

    public PageModifierAchat()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        SplitView6.Dock = DockStyle.Left;
        SplitView6.Width = 449;
        p18.BringToFront();
        if (Edit84.Width > 180) Edit84.Width = 180;

        DBGrid14.AutoGenerateColumns = false;
        DBGrid13.AutoGenerateColumns = false;
        DBGrid13.DataSource = _lines;
        DBGrid14.Visible = true;
        DBGrid14.BringToFront();

        ComboBox11.Items.Clear();
        ComboBox11.Items.AddRange(["Tous", "bon", "Facture", "CMD"]);
        ComboBox11.Text = "Tous";

        LUCombo5.Items.Clear();
        LUCombo5.Items.AddRange(["Espèce", "Chèque", "Virement", "À terme"]);

        Load += async (_, _) => await RefreshDocumentsAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshDocumentsAsync();
        };

        Edit84.TextChanged += async (_, _) => await RefreshDocumentsAsync();
        ComboBox11.SelectedIndexChanged += async (_, _) => await RefreshDocumentsAsync();

        DBGrid14.DoubleClick += async (_, _) => await OpenSelectedDocumentAsync();
        DBGrid14.SelectionChanged += async (_, _) => await PreviewSelectedDocumentAsync();
        DBGrid13.SelectionChanged += (_, _) => LoadSelectedLineIntoEditor();

        AdvGlowButton61.Click += (_, _) => AddProductFromPicker();
        AdvGlowButton24.Click += (_, _) => UpdateSelectedLine();
        AdvGlowButton60.Click += (_, _) => DeleteSelectedLine();

        AdvLUEdit213.TextChanged += (_, _) => RecalculateTotals();
        AdvLUEdit209.TextChanged += (_, _) => RecalculateTotals();
        AdvLUEdit208.TextChanged += (_, _) => RecalculateTotals();

        AdvGlowButton66.Click += async (_, _) => await SaveChangesAsync();
        AdvGlowButton103.Click += async (_, _) => await SaveChangesAsync();
        BitBtn25.Click += async (_, _) => await DeleteCurrentDocumentAsync();
        AdvGlowButton63.Click += (_, _) => ShowDocumentsGrid();
        BitBtn24.Click += (_, _) =>
        {
            if (_currentDoc != null)
                PrintService.PrintPurchaseDocument(_currentDoc, _lines.ToList(), owner: FindForm());
        };
    }

    private void ShowDocumentsGrid()
    {
        DBGrid13.Visible = false;
        DBGrid14.Visible = true;
        DBGrid14.BringToFront();
    }

    private void ShowLinesGrid()
    {
        DBGrid13.Visible = true;
        DBGrid13.BringToFront();
    }

    private async Task RefreshDocumentsAsync()
    {
        try
        {
            var typ = ComboBox11.Text is "Tous" or "" ? null : ComboBox11.Text.Trim();
            var docs = await _purchaseRepo.GetDocumentsAsync(null, null, Edit84.Text, typ);
            DBGrid14.DataSource = docs.ToList();
        }
        catch { }
    }

    private async Task PreviewSelectedDocumentAsync()
    {
        if (DBGrid14.CurrentRow?.DataBoundItem is not PurchaseDocument doc) return;
        await LoadDocumentHeaderAndLinesAsync(doc, switchToLines: false);
    }

    private async Task OpenSelectedDocumentAsync()
    {
        if (DBGrid14.CurrentRow?.DataBoundItem is not PurchaseDocument doc) return;
        await LoadDocumentHeaderAndLinesAsync(doc, switchToLines: true);
    }

    private async Task LoadDocumentHeaderAndLinesAsync(PurchaseDocument doc, bool switchToLines)
    {
        _currentDoc = await _purchaseRepo.GetDocumentByNumberAsync(doc.NmrR) ?? doc;
        var lines = await _purchaseRepo.GetLinesAsync(_currentDoc.NmrR);
        _lines.Clear();
        foreach (var l in lines) _lines.Add(l);

        AdvLUEdit70.Text = _currentDoc.Ref;
        Edit58.Text = _currentDoc.Raison;
        DateTimePicker14.Value = _currentDoc.DateR == default ? DateTime.Today : _currentDoc.DateR;
        LUCombo5.Text = _currentDoc.Paie;

        Edit86.Text = _currentDoc.Mont.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit208.Text = _currentDoc.Tva.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit209.Text = _currentDoc.Rms.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit210.Text = _currentDoc.Ttc.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit211.Text = _currentDoc.Vers.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit212.Text = _currentDoc.Rest.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit213.Text = _currentDoc.Vers.ToString("0.00", CultureInfo.InvariantCulture);

        AdvLUEdit205.Text = _currentDoc.Nom;
        AdvLUEdit206.Text = _currentDoc.NomE;
        AdvLUEdit204.Text = _currentDoc.DateE?.ToString("dd/MM/yyyy") ?? string.Empty;
        AdvLUEdit203.Text = _currentDoc.TimE;

        if (switchToLines) ShowLinesGrid();
    }

    private void LoadSelectedLineIntoEditor()
    {
        if (DBGrid13.CurrentRow?.DataBoundItem is not PurchaseLine line) return;
        GradientLabel334.Text = line.Nomp;
        Edit108.Text = line.Idref;
        AdvLUEdit18.Text = line.Qe.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit19.Text = line.Ue.ToString("0.##", CultureInfo.InvariantCulture);
        AdvLUEdit20.Text = line.Pe.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private void AddProductFromPicker()
    {
        if (_currentDoc == null) return;
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.SelectedProduct == null) return;
        var p = dlg.SelectedProduct;
        var amount = StockHelper.ComputeLineAmount(p.Pa, 1, 0, p.Qu);
        _lines.Add(new PurchaseLine
        {
            Nbr = _lines.Count + 1,
            NmrR = _currentDoc.NmrR,
            Idref = p.Idref,
            Nomp = p.Desi,
            Pe = p.Pa,
            Qe = 1,
            Ue = 0,
            Mt = amount,
            Mont = amount,
            Pv1 = p.Pu,
            Pv2 = p.Pch,
            Typ = _currentDoc.Typ,
            Dat = DateTimePicker14.Value.Date
        });
        RecalculateTotals();
    }

    private void UpdateSelectedLine()
    {
        if (DBGrid13.CurrentRow?.DataBoundItem is not PurchaseLine line) return;
        line.Qe = ParseDbl(AdvLUEdit18.Text, 1);
        line.Ue = ParseDbl(AdvLUEdit19.Text);
        line.Pe = ParseDec(AdvLUEdit20.Text);
        var amount = StockHelper.ComputeLineAmount(line.Pe, line.Qe, line.Ue, 1);
        line.Mont = amount;
        line.Mt = amount;
        DBGrid13.Refresh();
        RecalculateTotals();
    }

    private void DeleteSelectedLine()
    {
        if (DBGrid13.CurrentRow?.DataBoundItem is not PurchaseLine line) return;
        _lines.Remove(line);
        var i = 1;
        foreach (var l in _lines) l.Nbr = i++;
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        if (_currentDoc == null) return;
        var ht = _lines.Sum(l => l.Mont);
        var tva = ParseDec(AdvLUEdit208.Text);
        var rms = ParseDec(AdvLUEdit209.Text);
        var ttc = Math.Round(Math.Max(0m, ht - rms) + tva, 2);
        var vers = ParseDec(AdvLUEdit213.Text);
        var rest = Math.Round(ttc - vers, 2);

        Edit86.Text = ht.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit210.Text = ttc.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit211.Text = vers.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit212.Text = rest.ToString("0.00", CultureInfo.InvariantCulture);
    }

    private async Task SaveChangesAsync()
    {
        if (_currentDoc == null) return;
        _currentDoc.DateR = DateTimePicker14.Value.Date;
        _currentDoc.Paie = string.IsNullOrWhiteSpace(LUCombo5.Text) ? "Espèce" : LUCombo5.Text.Trim();
        _currentDoc.Rms = ParseDec(AdvLUEdit209.Text);
        _currentDoc.Tva = ParseDec(AdvLUEdit208.Text);
        _currentDoc.Vers = ParseDec(AdvLUEdit213.Text);

        await _purchaseRepo.UpdateAsync(_currentDoc, _lines.ToList(), SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage("Bon d'achat modifié avec succès.", FindForm());
        ShowDocumentsGrid();
        await RefreshDocumentsAsync();
    }

    private async Task DeleteCurrentDocumentAsync()
    {
        if (_currentDoc == null) return;
        if (QuestionMessageForm.Ask($"Supprimer le bon d'achat {_currentDoc.Ref} ?", FindForm()) != DialogResult.Yes)
            return;

        await _purchaseRepo.DeleteAsync(_currentDoc.NmrR, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        _currentDoc = null;
        _lines.Clear();
        ShowDocumentsGrid();
        await RefreshDocumentsAsync();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;

    private static double ParseDbl(string s, double fallback = 0) =>
        double.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : fallback;
}
