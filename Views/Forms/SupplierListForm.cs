using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class SupplierListForm : Form
{
    private readonly SupplierRepository _repo = new();

    public Supplier? SelectedSupplier { get; private set; }

    public SupplierListForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        DBGrid1.AutoGenerateColumns = false;
        Load += async (_, _) => await RefreshAsync();
        edt1.TextChanged += async (_, _) => await RefreshAsync();
        DBGrid1.SelectionChanged += (_, _) => PreviewCurrent();
        DBGrid1.DoubleClick += (_, _) => ConfirmSelection();
        AdvGlowButton1.Click += (_, _) => ConfirmSelection();
        AdvMetroButton1.Click += (_, _) => { DialogResult = DialogResult.Cancel; Close(); };
    }

    private async Task RefreshAsync()
    {
        try
        {
            var rows = await _repo.GetAllAsync(edt1.Text);
            DBGrid1.DataSource = rows.ToList();
        }
        catch { }
    }

    private void PreviewCurrent()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is not Supplier s) return;
        mob1.Text = s.Mob1;
        mob2.Text = s.Mob2;
        adr1.Text = s.Adr;
        adr2.Text = s.Adr2;
        email2.Text = s.Emailw;
        email1.Text = s.Emailp;
        rc.Text = s.Rc;
        ai.Text = s.Ai;
        mf.Text = s.Mf;
        mobtel.Text = s.Nis;
        webs.Text = s.Websit;
        noc.Text = s.Compt;
    }

    private void ConfirmSelection()
    {
        if (DBGrid1.CurrentRow?.DataBoundItem is Supplier s)
        {
            SelectedSupplier = s;
            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
