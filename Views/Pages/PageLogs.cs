using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Pages;

public partial class PageLogs : UserControl
{
    private readonly LogRepository _logRepo = new();

    public PageLogs()
    {
        InitializeComponent();
        ConfigureGrid();
        WireEvents();
    }

    private void ConfigureGrid()
    {
        DBAdvGrid4.AutoGenerateColumns = false;
        DBAdvGrid4.Columns.Clear();
        DBAdvGrid4.AddColumn("colId", "N°", "Idd", 70, DataGridViewContentAlignment.MiddleCenter);
        DBAdvGrid4.AddColumn("colDate", "Date", "Dat", 130, DataGridViewContentAlignment.MiddleCenter);
        DBAdvGrid4.AddColumn("colTime", "Heure", "Tim", 90, DataGridViewContentAlignment.MiddleCenter);
        DBAdvGrid4.AddColumn("colUser", "Utilisateur", "Userr", 140, DataGridViewContentAlignment.MiddleCenter);
        DBAdvGrid4.AddColumn("colTyp", "Type", "Typ", 100, DataGridViewContentAlignment.MiddleCenter);
        DBAdvGrid4.AddColumn("colOp", "Opération (LOG)", "Op", 540, DataGridViewContentAlignment.MiddleLeft);
        DBAdvGrid4.AddColumn("colRef", "Référence", "Ref", 180, DataGridViewContentAlignment.MiddleCenter);
    }

    private void WireEvents()
    {
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && SessionService.Instance.IsConnected)
                await RefreshLogsAsync();
        };

        AdvLUEdit125.TextChanged += async (_, _) =>
        {
            if (Visible && !DesignMode && SessionService.Instance.IsConnected)
                await RefreshLogsAsync();
        };

        AdvGlowButton85.Click += async (_, _) => await DeleteSelectedOrClearAsync();
    }

    public async Task RefreshLogsAsync()
    {
        try
        {
            var rows = await _logRepo.GetLogsAsync(AdvLUEdit125.Text);
            DBAdvGrid4.DataSource = rows.ToList();
        }
        catch
        {
            // Ignore transient UI refresh errors
        }
    }

    private async Task DeleteSelectedOrClearAsync()
    {
        if (!SessionService.Instance.IsAdmin)
        {
            MessageBox.Show("Action réservée aux administrateurs.", "LOG", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (DBAdvGrid4.CurrentRow?.DataBoundItem is AuditLogEntry entry)
        {
            if (QuestionMessageForm.Ask("Supprimer cette ligne du journal LOG ?", FindForm()) == DialogResult.Yes)
            {
                await _logRepo.DeleteLogAsync(entry.Idd);
                await RefreshLogsAsync();
            }
            return;
        }

        if (QuestionMessageForm.Ask("Vider tout le journal LOG ?", FindForm()) == DialogResult.Yes)
        {
            await _logRepo.ClearAllLogsAsync();
            await RefreshLogsAsync();
        }
    }
}
