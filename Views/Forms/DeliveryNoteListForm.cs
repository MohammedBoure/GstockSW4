using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class DeliveryNoteListForm : Form
{
    public sealed class SelectableDeliveryRow
    {
        public bool Bde { get; set; }
        public string Ref => Doc.Ref;
        public string Raison => Doc.Raison;
        public int Nbr => Doc.Nbr;
        public decimal Mont => Doc.Ttc;
        public string Emailw => Doc.Liv;
        public SaleDocument Doc { get; }

        public SelectableDeliveryRow(SaleDocument doc) => Doc = doc;
    }

    private readonly SalesRepository _salesRepo = new();
    private List<SelectableDeliveryRow> _rows = [];

    public DeliveryNoteListForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();

        DBGrid1.CellClick += (_, e) =>
        {
            if (e.RowIndex >= 0 && e.RowIndex < _rows.Count)
            {
                _rows[e.RowIndex].Bde = !_rows[e.RowIndex].Bde;
                DBGrid1.Refresh();
            }
        };

        BitBtn27.Click += (_, _) =>
        {
            foreach (var r in _rows) r.Bde = true;
            DBGrid1.Refresh();
        };
        AdvGlowButton1.Click += (_, _) =>
        {
            foreach (var r in _rows) r.Bde = false;
            DBGrid1.Refresh();
        };

        btn2.Click += (_, _) =>
        {
            var selected = _rows.Where(r => r.Bde).Select(r => r.Doc).ToList();
            if (selected.Count == 0) selected = _rows.Select(r => r.Doc).ToList();
            PrintService.PrintDeliveryBordereau(selected, this);
        };

        Image29.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var docs = await _salesRepo.GetDocumentsAsync();
            _rows = docs.Select(d => new SelectableDeliveryRow(d)).ToList();
            DBGrid1.DataSource = _rows;
        }
        catch { }
    }
}
