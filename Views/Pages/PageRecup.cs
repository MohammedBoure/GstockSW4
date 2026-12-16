using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Views.Forms;

namespace GStockSW4.Views.Pages;

public partial class PageRecup : UserControl
{
    private readonly ExpenseRepository _repo = new();
    private readonly Label _summaryLabel = new();

    public PageRecup()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        _summaryLabel.Location = new Point(20, 48);
        _summaryLabel.Size = new Size(440, 80);
        _summaryLabel.Font = new Font("Segoe UI", 10.5f, FontStyle.Bold);
        _summaryLabel.ForeColor = Color.FromArgb(21, 98, 163);
        Panel57.Controls.Add(_summaryLabel);

        var btnFixed = new Button
        {
            Text = "Gérer les charges fixes (Recup)",
            Location = new Point(20, 140),
            Size = new Size(280, 42),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(45, 152, 218),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnFixed.Click += async (_, _) =>
        {
            using var f = new FixedExpensesRecupForm();
            f.ShowDialog(FindForm());
            await RefreshSummaryAsync();
        };
        Panel57.Controls.Add(btnFixed);

        var btnExpenses = new Button
        {
            Text = "Gérer les dépenses variables (Frais)",
            Location = new Point(20, 56),
            Size = new Size(280, 42),
            FlatStyle = FlatStyle.Flat,
            BackColor = Color.FromArgb(69, 170, 242),
            ForeColor = Color.White,
            Font = new Font("Segoe UI", 9.5f, FontStyle.Bold),
            Cursor = Cursors.Hand
        };
        btnExpenses.Click += async (_, _) =>
        {
            using var f = new ExpensesForm();
            f.ShowDialog(FindForm());
            await RefreshSummaryAsync();
        };
        Panel58.Controls.Add(btnExpenses);

        Load += async (_, _) => await RefreshSummaryAsync();
        VisibleChanged += async (_, _) =>
        {
            if (Visible && !DesignMode) await RefreshSummaryAsync();
        };
    }

    private async Task RefreshSummaryAsync()
    {
        try
        {
            var fixedList = await _repo.GetFixedExpensesAsync();
            var fraisList = await _repo.GetExpensesAsync(new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1), DateTime.Today);
            _summaryLabel.Text =
                $"Charges fixes actives ({fixedList.Count}) : {fixedList.Sum(x => x.Mon):0.00} DA\r\n" +
                $"Dépenses variables du mois ({fraisList.Count}) : {fraisList.Sum(x => x.Mon):0.00} DA";
        }
        catch { }
    }
}
