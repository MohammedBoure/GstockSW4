using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;

namespace GStockSW4.Views.Forms;

public partial class DocumentInfoForm : Form
{
    public sealed class DocumentInfoLine
    {
        public int Nbr { get; set; }
        public string Nompm { get; set; } = string.Empty;
        public double Qm { get; set; }
        public double Um { get; set; }
        public decimal Pm { get; set; }
        public decimal Montm { get; set; }
    }

    private readonly SalesRepository _salesRepo = new();
    private List<DocumentInfoLine> _allLines = [];

    public DocumentInfoForm()
    {
        InitializeComponent();
        WireEvents();
    }

    public void LoadLines(string title, IReadOnlyList<DocumentInfoLine> lines)
    {
        gl1.Text = string.IsNullOrWhiteSpace(title) ? "Infos" : title;
        _allLines = lines.ToList();
        ApplyFilter();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid15.AutoGenerateColumns = false;
        Load += async (_, _) => await LoadDefaultIfEmptyAsync();
        Edit115.TextChanged += (_, _) => ApplyFilter();
        AdvMetroButton1.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task LoadDefaultIfEmptyAsync()
    {
        if (_allLines.Count > 0) return;
        try
        {
            var latest = (await _salesRepo.GetDocumentsAsync()).FirstOrDefault();
            if (latest == null) return;
            var lines = await _salesRepo.GetLinesAsync(latest.NmrF);
            LoadLines($"Détails : {latest.Ref}", lines.Select(l => new DocumentInfoLine
            {
                Nbr = l.Nbr,
                Nompm = l.Nomp,
                Qm = l.Qv,
                Um = l.Uv,
                Pm = l.Pv,
                Montm = l.Mont
            }).ToList());
        }
        catch { }
    }

    private void ApplyFilter()
    {
        var q = Edit115.Text.Trim();
        var filtered = string.IsNullOrEmpty(q)
            ? _allLines
            : _allLines.Where(x => x.Nompm.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        DBGrid15.DataSource = filtered;
        AdvLUEdit102.Text = filtered.Count.ToString(CultureInfo.InvariantCulture);
        AdvLUEdit103.Text = filtered.Sum(x => x.Montm).ToString("0.00", CultureInfo.InvariantCulture);
    }
}
