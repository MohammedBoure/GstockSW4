using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class ClientSearchForm : Form
{
    private readonly ClientRepository _repo = new();

    public Client? SelectedClient { get; private set; }

    public ClientSearchForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        dbgrd1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        edt1.TextChanged += async (_, _) => await RefreshAsync();
        dbgrd1.SelectionChanged += (_, _) => PreviewCurrent();
        dbgrd1.DoubleClick += (_, _) => ConfirmSelection();
        BitBtn3.Click += (_, _) => ConfirmSelection();
        AdvMetroButton1.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var rows = await _repo.GetAllAsync(edt1.Text);
            dbgrd1.DataSource = rows.ToList();
        }
        catch { }
    }

    private void PreviewCurrent()
    {
        if (dbgrd1.CurrentRow?.DataBoundItem is not Client c) return;
        mob1.Text = c.Mob1;
        mob2.Text = c.Mob2;
        adr1.Text = c.Adr;
        adr2.Text = c.Adr2;
        email2.Text = c.Emailw;
        email1.Text = c.Emailp;
        rc.Text = c.Rc;
        ai.Text = c.Ai;
        mf.Text = c.Mf;
        mobtel.Text = c.Nis;
        webs.Text = c.Websit;
        noc.Text = c.Compt;
    }

    private void ConfirmSelection()
    {
        if (dbgrd1.CurrentRow?.DataBoundItem is Client c)
        {
            SelectedClient = c;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
