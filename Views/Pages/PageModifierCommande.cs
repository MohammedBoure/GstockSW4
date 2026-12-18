using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageModifierCommande : UserControl
{
    private readonly SalesRepository _salesRepo = new();
    private readonly BindingList<SaleLine> _lines = [];
    private SaleDocument? _currentDoc;
    private string? _typFilter;
    private DateTime? _fromFilter;
    private DateTime? _toFilter;

    public PageModifierCommande()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        // Ensure SplitView2 (p7) docks cleanly on Left next to Fill panel (p8) without overlap
        SplitView2.Dock = DockStyle.Left;
        SplitView2.Width = 449;
        p8.BringToFront();

        DBGrid3.AutoGenerateColumns = false;
        DBGrid6.AutoGenerateColumns = false;
        DBGrid6.DataSource = _lines;
        DBGrid3.Visible = true;
        DBGrid3.BringToFront();
        foreach (DataGridViewColumn col in DBGrid3.Columns)
            if (string.IsNullOrWhiteSpace(col.HeaderText)) col.Visible = false;
        foreach (DataGridViewColumn col in DBGrid6.Columns)
            if (string.IsNullOrWhiteSpace(col.HeaderText)) col.Visible = false;

        var btnPrintDoc = new Button
        {
            Text = "Imprimer Document",
            Location = new Point(10, 575),
            Size = new Size(165, 32),
            BackColor = Color.FromArgb(30, 92, 148),
            ForeColor = Color.White,
            FlatStyle = FlatStyle.Flat,
            Font = UiFontStore.GetFont("Segoe UI", 8.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        if (AdvLUEdit132.Width > 380) AdvLUEdit132.Width = 380;
        btnPrintDoc.FlatAppearance.BorderSize = 0;
        btnPrintDoc.Click += (_, _) =>
        {
            if (_currentDoc == null) return;
            PrintService.PrintSaleDocument(_currentDoc, _lines.ToList(), owner: FindForm());
        };
        p7.Controls.Add(btnPrintDoc);
        btnPrintDoc.BringToFront();

        LUCombo20.Items.Clear();
        LUCombo20.Items.AddRange(["bon", "Facture", "Proforma", "Avoire"]);
        LUCombo12.Items.Clear();
        LUCombo12.Items.AddRange(["Payé", "Avance", "Crédit", "Proforma"]);
        LUCombo13.Items.Clear();
        LUCombo13.Items.AddRange(["Espèce", "Chèque", "Virement", "À terme"]);

        Load += async (_, _) =>
        {
            ApplyPermissions();
            await RefreshDocumentsAsync();
        };
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode)
            {
                ApplyPermissions();
                await RefreshDocumentsAsync();
            }
        };

        AdvGlowButton6.Click += async (_, _) => { _fromFilter = DateTime.Today; _toFilter = DateTime.Today; await RefreshDocumentsAsync(); };
        AdvGlowButton7.Click += async (_, _) => { _fromFilter = DateTime.Today.AddDays(-7); _toFilter = DateTime.Today; await RefreshDocumentsAsync(); };
        AdvGlowButton136.Click += async (_, _) => { _fromFilter = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1); _toFilter = DateTime.Today; await RefreshDocumentsAsync(); };
        AdvGlowButton64.Click += async (_, _) => { _fromFilter = ADP1.Value.Date; _toFilter = ADP2.Value.Date; await RefreshDocumentsAsync(); };

        Edit39.TextChanged += async (_, _) => await RefreshDocumentsAsync();
        AdvLUEdit132.TextChanged += async (_, _) => await RefreshDocumentsAsync();
        advb.Click += async (_, _) => { _typFilter = "bon"; await RefreshDocumentsAsync(); };
        advf.Click += async (_, _) => { _typFilter = "Facture"; await RefreshDocumentsAsync(); };
        advp.Click += async (_, _) => { _typFilter = "Proforma"; await RefreshDocumentsAsync(); };
        adva.Click += async (_, _) => { _typFilter = "Avoire"; await RefreshDocumentsAsync(); };

        DBGrid3.DoubleClick += async (_, _) => await OpenSelectedDocumentAsync();
        DBGrid3.SelectionChanged += async (_, _) => await PreviewSelectedDocumentAsync();
        DBGrid6.SelectionChanged += (_, _) => LoadSelectedLineIntoEditor();

        AdvMetroButton7.Click += (_, _) => ShowDocumentsGrid();
        AdvShapeButton61.Click += async (_, _) =>
        {
            _typFilter = null;
            _fromFilter = null;
            _toFilter = null;
            Edit39.Text = string.Empty;
            ShowDocumentsGrid();
            await RefreshDocumentsAsync();
        };

        BitBtn13.Click += (_, _) => AddProductFromPicker();
        AdvGlowButton113.Click += (_, _) => UpdateSelectedLine();
        btn2.Click += (_, _) => DeleteSelectedLine();
        AdvLUEdit151.TextChanged += (_, _) => RecalculateTotals();
        Edit71.TextChanged += (_, _) => RecalculateTotals();
        Edit29.TextChanged += (_, _) => RecalculateTotals();

        BitBtn48.Click += async (_, _) => await SaveChangesAsync();
        BitBtn40.Click += async (_, _) => await DeleteCurrentDocumentAsync();
        AdvGlowButton83.Click += (_, _) => ShowDocumentsGrid();
        BitBtn50.Click += async (_, _) => await OpenSelectedDocumentAsync();
    }

    private void ShowDocumentsGrid()
    {
        DBGrid6.Visible = false;
        DBGrid3.Visible = true;
        DBGrid3.BringToFront();
    }

    private void ShowLinesGrid()
    {
        DBGrid6.Visible = true;
        DBGrid6.BringToFront();
    }

    private async Task RefreshDocumentsAsync()
    {
        try
        {
            var search = !string.IsNullOrWhiteSpace(Edit39.Text) ? Edit39.Text : AdvLUEdit132.Text;
            var docs = await _salesRepo.GetDocumentsAsync(_fromFilter, _toFilter, search, _typFilter);
            DBGrid3.DataSource = docs.ToList();
        }
        catch { }
    }

    private async Task PreviewSelectedDocumentAsync()
    {
        if (DBGrid3.CurrentRow?.DataBoundItem is not SaleDocument doc) return;
        await LoadDocumentHeaderAndLinesAsync(doc, switchToLines: false);
    }

    private async Task OpenSelectedDocumentAsync()
    {
        if (DBGrid3.CurrentRow?.DataBoundItem is not SaleDocument doc) return;
        await LoadDocumentHeaderAndLinesAsync(doc, switchToLines: true);
    }

    private async Task LoadDocumentHeaderAndLinesAsync(SaleDocument doc, bool switchToLines)
    {
        _currentDoc = await _salesRepo.GetDocumentByNumberAsync(doc.NmrF) ?? doc;
        var lines = await _salesRepo.GetLinesAsync(_currentDoc.NmrF);
        _lines.Clear();
        foreach (var l in lines) _lines.Add(l);

        Edit65.Text = _currentDoc.Ref;
        GradientLabel234.Text = _currentDoc.Raison;
        DateTimePicker2.Value = _currentDoc.DateF == default ? DateTime.Today : _currentDoc.DateF;
        LUCombo20.Text = _currentDoc.Typ;
        LUCombo12.Text = _currentDoc.Etat;
        LUCombo13.Text = _currentDoc.Paie;

        Edit27.Text = _currentDoc.Mont.ToString("0.00", CultureInfo.InvariantCulture);
        Edit29.Text = _currentDoc.Tva.ToString("0.00", CultureInfo.InvariantCulture);
        Edit71.Text = _currentDoc.Rms.ToString("0.00", CultureInfo.InvariantCulture);
        Edit28.Text = _currentDoc.Ttc.ToString("0.00", CultureInfo.InvariantCulture);
        var canSeeProfit = UserPermissionsService.Current.AllowViewProfitAndPurchaseCost;
        Edit30.Text = canSeeProfit
            ? _currentDoc.Profi.ToString("0.00", CultureInfo.InvariantCulture)
            : "****";
        AdvLUEdit149.Text = _currentDoc.Vers.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit150.Text = _currentDoc.Rest.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit151.Text = _currentDoc.Vers.ToString("0.00", CultureInfo.InvariantCulture);

        AdvLUEdit5.Text = _currentDoc.Nom;
        AdvLUEdit7.Text = _currentDoc.NomE;
        AdvLUEdit4.Text = _currentDoc.DateE?.ToString("dd/MM/yyyy") ?? string.Empty;
        AdvLUEdit3.Text = _currentDoc.TimE;
        AdvLUEdit123.Text = _lines.Count.ToString(CultureInfo.InvariantCulture);

        if (switchToLines) ShowLinesGrid();
    }

    private void LoadSelectedLineIntoEditor()
    {
        if (DBGrid6.CurrentRow?.DataBoundItem is not SaleLine line) return;
        GradientLabel235.Text = line.Nomp;
        Edit33.Text = line.Qv.ToString("0.##", CultureInfo.InvariantCulture);
        Edit140.Text = line.Uv.ToString("0.##", CultureInfo.InvariantCulture);
        Edit34.Text = line.Pv.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit51.Text = line.Rmsc.ToString("0.##", CultureInfo.InvariantCulture);
    }

    private void AddProductFromPicker()
    {
        if (_currentDoc == null) return;
        using var dlg = new ProductListForm();
        if (dlg.ShowDialog(FindForm()) != DialogResult.OK || dlg.SelectedProduct == null) return;
        var p = dlg.SelectedProduct;
        var pv = p.Pu > 0 ? p.Pu : p.Pch;
        var amount = StockHelper.ComputeLineAmount(pv, 1, 0, p.Qu);
        _lines.Add(new SaleLine
        {
            Nbr = (short)(_lines.Count + 1),
            NmrF = _currentDoc.NmrF,
            Idref = p.Idref,
            Nomp = p.Desi,
            Pv = pv,
            Pa = p.Pa,
            Qv = 1,
            Uv = 0,
            Mt = (double)amount,
            Mont = amount,
            Profi = pv - p.Pa,
            Unim = p.Mesu,
            Typ = _currentDoc.Typ,
            Dat = DateTimePicker2.Value.Date
        });
        RecalculateTotals();
    }

    private void UpdateSelectedLine()
    {
        if (DBGrid6.CurrentRow?.DataBoundItem is not SaleLine line) return;
        line.Qv = ParseDbl(Edit33.Text, 1);
        line.Uv = ParseDbl(Edit140.Text);
        line.Pv = ParseDec(Edit34.Text);
        line.Rmsc = ParseDbl(AdvLUEdit51.Text);
        var amount = StockHelper.ComputeLineAmount(line.Pv, line.Qv, line.Uv, 1, line.Rmsc);
        line.Mont = amount;
        line.Mt = (double)amount;
        DBGrid6.Refresh();
        RecalculateTotals();
    }

    private void DeleteSelectedLine()
    {
        if (!UserPermissionsService.Current.AllowDeleteDocuments) return;
        if (DBGrid6.CurrentRow?.DataBoundItem is not SaleLine line) return;
        _lines.Remove(line);
        short i = 1;
        foreach (var l in _lines) l.Nbr = i++;
        RecalculateTotals();
    }

    private void RecalculateTotals()
    {
        if (_currentDoc == null) return;
        var ht = _lines.Sum(l => l.Mont);
        var tva = ParseDec(Edit29.Text);
        var rms = ParseDec(Edit71.Text);
        var ttc = Math.Round(Math.Max(0m, ht - rms) + tva, 2);
        var vers = ParseDec(AdvLUEdit151.Text);
        var rest = Math.Round(ttc - vers, 2);

        Edit27.Text = ht.ToString("0.00", CultureInfo.InvariantCulture);
        Edit28.Text = ttc.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit149.Text = vers.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit150.Text = rest.ToString("0.00", CultureInfo.InvariantCulture);
        AdvLUEdit123.Text = _lines.Count.ToString(CultureInfo.InvariantCulture);
    }

    private async Task SaveChangesAsync()
    {
        if (_currentDoc == null) return;
        _currentDoc.DateF = DateTimePicker2.Value.Date;
        _currentDoc.Typ = string.IsNullOrWhiteSpace(LUCombo20.Text) ? _currentDoc.Typ : LUCombo20.Text.Trim();
        _currentDoc.Paie = string.IsNullOrWhiteSpace(LUCombo13.Text) ? "Espèce" : LUCombo13.Text.Trim();
        _currentDoc.Rms = ParseDec(Edit71.Text);
        _currentDoc.Tva = ParseDec(Edit29.Text);
        _currentDoc.Vers = ParseDec(AdvLUEdit151.Text);

        await _salesRepo.UpdateAsync(_currentDoc, _lines.ToList(), SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        SuccessMessageForm.ShowMessage("Document modifié avec succès.", FindForm());
        ShowDocumentsGrid();
        await RefreshDocumentsAsync();
    }

    private void ApplyPermissions()
    {
        var perms = UserPermissionsService.Current;
        BitBtn40.Enabled = perms.AllowDeleteDocuments;
        btn2.Enabled = perms.AllowDeleteDocuments;
        Edit30.Visible = perms.AllowViewProfitAndPurchaseCost;
        GradientLabel51.Visible = perms.AllowViewProfitAndPurchaseCost;
    }

    private async Task DeleteCurrentDocumentAsync()
    {
        if (!UserPermissionsService.Current.AllowDeleteDocuments)
        {
            MessageBox.Show("Suppression non autorisée pour ce compte.", "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }
        if (_currentDoc == null) return;
        if (QuestionMessageForm.Ask($"Supprimer le document {_currentDoc.Ref} ?", FindForm()) != DialogResult.Yes)
            return;

        await _salesRepo.DeleteAsync(_currentDoc.NmrF, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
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
