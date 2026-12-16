using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;

namespace GStockSW4.Views.Forms;

public partial class ClientListForm : Form
{
    private readonly ClientRepository _repo = new();
    private readonly LookupTextBox _searchBox = new();
    private readonly StyledDataGridView _grid = new();

    public Client? SelectedClient { get; private set; }

    public ClientListForm()
    {
        InitializeComponent();
        BuildLayout();
    }

    private void BuildLayout()
    {
        KeyPreview = true;
        ClientSize = new Size(760, 500);
        StartPosition = FormStartPosition.CenterParent;

        var topPanel = new Panel { Dock = DockStyle.Top, Height = 46, BackColor = Color.FromArgb(240, 245, 250), Padding = new Padding(10, 8, 10, 8) };
        _searchBox.Dock = DockStyle.Fill;
        _searchBox.Font = new Font("Segoe UI", 10f);
        topPanel.Controls.Add(_searchBox);

        _grid.Dock = DockStyle.Fill;
        _grid.AutoGenerateColumns = false;
        _grid.AddColumn("", "Code", "Nclient", 90, DataGridViewContentAlignment.MiddleCenter);
        _grid.AddColumn("", "Raison sociale", "Raison", 320, DataGridViewContentAlignment.MiddleLeft);
        _grid.AddColumn("", "Téléphone", "Tel", 150, DataGridViewContentAlignment.MiddleCenter);
        _grid.AddColumn("", "Adresse", "Adr", 180, DataGridViewContentAlignment.MiddleLeft);

        Controls.Add(_grid);
        Controls.Add(topPanel);

        Load += async (_, _) => await RefreshAsync();
        _searchBox.TextChanged += async (_, _) => await RefreshAsync();
        _grid.DoubleClick += (_, _) => ConfirmSelection();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task RefreshAsync()
    {
        try { _grid.DataSource = (await _repo.GetAllAsync(_searchBox.Text)).ToList(); }
        catch { }
    }

    private void ConfirmSelection()
    {
        if (_grid.CurrentRow?.DataBoundItem is not Client c) return;
        SelectedClient = c;
        DialogResult = DialogResult.OK;
        Close();
    }
}
