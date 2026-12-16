using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class TablesSelectorForm : Form
{
    private readonly TableRepository _repo = new();
    private string _currentFloor = string.Empty;

    public string? SelectedTable { get; private set; }

    public TablesSelectorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        DBGrid4.AutoGenerateColumns = false;
        DBAdvGrid1.AutoGenerateColumns = false;

        Load += async (_, _) => await RefreshAsync();
        BitBtn1.Click += async (_, _) => await AddTableAsync();
        DBGrid4.DoubleClick += (_, _) => SelectFromGrid();

        var floors = new[] { fl1, fl2, fl3, fl4, fl5, fl6 };
        foreach (var fl in floors)
        {
            fl.Click += async (_, _) =>
            {
                _currentFloor = fl.Text;
                await RefreshAsync();
            };
        }

        var slotBtns = new[] { AdvGlowButton2, AdvGlowButton3, AdvGlowButton4, AdvGlowButton5, AdvGlowButton6, AdvGlowButton7, AdvGlowButton8 };
        foreach (var b in slotBtns)
        {
            b.Click += (_, _) =>
            {
                SelectedTable = b.Text;
                DialogResult = DialogResult.OK;
                Close();
            };
        }

        Image29.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var rows = await _repo.GetAllAsync(string.IsNullOrWhiteSpace(_currentFloor) ? null : _currentFloor);
            DBGrid4.DataSource = rows.ToList();
            DBAdvGrid1.DataSource = rows.GroupBy(t => t.Floor).Select(g => g.First()).ToList();

            var slotBtns = new[] { AdvGlowButton2, AdvGlowButton3, AdvGlowButton4, AdvGlowButton5, AdvGlowButton6, AdvGlowButton7, AdvGlowButton8 };
            for (var i = 0; i < slotBtns.Length; i++)
            {
                slotBtns[i].Text = i < rows.Count ? rows[i].Tablnbr : $"T{i + 1:D2}";
            }
        }
        catch { }
    }

    private async Task AddTableAsync()
    {
        var name = Edit1.Text.Trim();
        if (string.IsNullOrEmpty(name)) return;
        await _repo.AddAsync(name, string.IsNullOrWhiteSpace(_currentFloor) ? "Etage 01" : _currentFloor);
        Edit1.Text = string.Empty;
        await RefreshAsync();
    }

    private void SelectFromGrid()
    {
        if (DBGrid4.CurrentRow?.DataBoundItem is not TableEntry t) return;
        SelectedTable = t.Tablnbr;
        DialogResult = DialogResult.OK;
        Close();
    }
}
