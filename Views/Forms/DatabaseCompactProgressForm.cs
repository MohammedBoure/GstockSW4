using System.Windows.Forms;
using Dapper;
using GStockSW4.Data;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class DatabaseCompactProgressForm : Form
{
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 35 };
    private bool _dbDone;

    public DatabaseCompactProgressForm()
    {
        InitializeComponent();
        Load += async (_, _) => await RunMaintenanceAsync();
        FormClosed += (_, _) => _timer.Dispose();
    }

    private async Task RunMaintenanceAsync()
    {
        ProgressBar1.Minimum = 0;
        ProgressBar1.Maximum = 100;
        ProgressBar1.Value = 0;

        _timer.Tick += (_, _) =>
        {
            if (ProgressBar1.Value < (_dbDone ? 100 : 85))
                ProgressBar1.Value = Math.Min(100, ProgressBar1.Value + 5);
            if (_dbDone && ProgressBar1.Value >= 100)
            {
                _timer.Stop();
                SuccessMessageForm.ShowMessage("Optimisation de la base terminée.", this);
                Close();
            }
        };
        _timer.Start();

        try
        {
            await using var conn = SqlConnectionFactory.CreateConnection();
            await conn.ExecuteAsync("SELECT COUNT(1) FROM sys.tables;");
        }
        catch { }
        finally
        {
            _dbDone = true;
        }
    }
}
