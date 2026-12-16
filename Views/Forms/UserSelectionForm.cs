using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class UserSelectionForm : Form
{
    private readonly AccountRepository _repo = new();

    public Account? SelectedAccount { get; private set; }

    public UserSelectionForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        Load += async (_, _) => await LoadUsersAsync();
        AdvMetroButton1.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        BitBtn3.Click += (_, _) => ConfirmSelection();
        DBGrid1.DoubleClick += (_, _) => ConfirmSelection();
        DBGrid1.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                ConfirmSelection();
            }
        };
    }

    private async Task LoadUsersAsync()
    {
        try
        {
            var users = await _repo.GetSelectableUsersAsync();
            DBGrid1.AutoGenerateColumns = false;
            DBGrid1.DataSource = users.ToList();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erreur lors du chargement des utilisateurs: {ex.Message}", "GStockSW4", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ConfirmSelection()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is Account acc)
        {
            SelectedAccount = acc;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
