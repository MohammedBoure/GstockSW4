using System.Globalization;
using System.Windows.Forms;
using GStockSW4.Data;
using GStockSW4.Models;
using GStockSW4.Services;
using GStockSW4.Views.Dialogs;

namespace GStockSW4.Views.Forms;

public partial class PosClientCreditForm : Form
{
    private readonly ClientRepository _clientRepo = new();
    private readonly SalesRepository _salesRepo = new();
    private Client? _selectedClient;
    private bool _isManualCreditMode;

    public Client? SelectedClient { get; private set; }

    public PosClientCreditForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        dbgrd1.AutoGenerateColumns = false;
        DBGrid4.AutoGenerateColumns = false;
        DBAdvGrid1.AutoGenerateColumns = false;
        DBAdvGrid2.AutoGenerateColumns = false;
        DBAdvGrid3.AutoGenerateColumns = false;
        DBAdvGrid4.AutoGenerateColumns = false;

        RzComboBox1.Items.Clear();
        RzComboBox1.Items.AddRange(["Espèce", "Chèque", "Virement"]);
        RzComboBox1.Text = "Espèce";

        Load += async (_, _) => await RefreshClientsAsync();
        search.TextChanged += async (_, _) => await RefreshClientsAsync();
        AdvLUEdit110.TextChanged += async (_, _) => await RefreshClientsAsync();
        dbgrd1.SelectionChanged += async (_, _) => await LoadSelectedClientDetailsAsync();

        AdvGlowButton9.Click += (_, _) => ShowGrid(DBGrid4);
        creb.Click += (_, _) => { _isManualCreditMode = true; ShowGrid(DBAdvGrid1); };
        verb.Click += (_, _) => { _isManualCreditMode = false; ShowGrid(DBAdvGrid2); };
        AdvGlowButton3.Click += (_, _) => ShowGrid(DBAdvGrid3);
        AdvGlowButton12.Click += (_, _) => ShowGrid(DBAdvGrid3);
        AdvGlowButton11.Click += (_, _) => { Panel4.Visible = !Panel4.Visible; Panel4.BringToFront(); };

        btn3.Click += async (_, _) => await PostMovementAsync(isCredit: _isManualCreditMode);
        btn5.Click += async (_, _) => await PostMovementAsync(isCredit: true);
        ab.Click += async (_, _) => await SaveLoyaltySettingsAsync();

        AdvGlowButton13.Click += async (_, _) => await AddClientAsync();
        AdvGlowButton2.Click += async (_, _) => await EditClientAsync();
        btn1.Click += async (_, _) => await DeleteClientAsync();
        BitBtn3.Click += (_, _) => SelectAndClose();
        AdvGlowButton5.Click += (_, _) => Close();
        AdvMetroButton2.Click += (_, _) => Close();
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private void ShowGrid(Control grid)
    {
        DBGrid4.Visible = grid == DBGrid4;
        DBAdvGrid1.Visible = grid == DBAdvGrid1;
        DBAdvGrid2.Visible = grid == DBAdvGrid2;
        DBAdvGrid3.Visible = grid == DBAdvGrid3;
        grid.BringToFront();
    }

    private async Task RefreshClientsAsync()
    {
        try
        {
            var q = !string.IsNullOrWhiteSpace(search.Text) ? search.Text : AdvLUEdit110.Text;
            dbgrd1.DataSource = (await _clientRepo.GetAllAsync(q)).ToList();
        }
        catch { }
    }

    private async Task LoadSelectedClientDetailsAsync()
    {
        if (dbgrd1.CurrentRow?.DataBoundItem is not Client c) return;
        _selectedClient = c;
        try
        {
            var bal = await _clientRepo.GetBalanceSummaryAsync(c.Nclient);
            edt2.Text = bal.Montant.ToString("0.00", CultureInfo.InvariantCulture);
            edt3.Text = bal.Verse.ToString("0.00", CultureInfo.InvariantCulture);
            edt4.Text = bal.Credit.ToString("0.00", CultureInfo.InvariantCulture);

            var moves = await _clientRepo.GetCreditsAsync(c.Nclient);
            DBAdvGrid1.DataSource = moves.Where(m => m.Res > 0 || m.Mon > 0).ToList();
            DBAdvGrid2.DataSource = moves.Where(m => m.Ver > 0).ToList();
            DBAdvGrid4.DataSource = moves.Where(m => m.Ver > 0).ToList();

            var docs = await _salesRepo.GetDocumentsAsync(search: c.Raison);
            DBGrid4.DataSource = docs.Where(d => string.Equals(d.Nclient, c.Nclient, StringComparison.OrdinalIgnoreCase)).ToList();

            DBAdvGrid3.DataSource = (await _clientRepo.GetLoyaltyCardsAsync(c.Nclient)).ToList();
        }
        catch { }
    }

    private async Task PostMovementAsync(bool isCredit)
    {
        if (_selectedClient == null) return;
        var amt = ParseDec(isCredit ? edt5.Text : edt6.Text);
        if (amt <= 0m) amt = ParseDec(edt5.Text) > 0m ? ParseDec(edt5.Text) : ParseDec(edt6.Text);
        if (amt <= 0m) return;

        var op = SessionService.Instance.CurrentUser?.Nom ?? "ADMIN";
        var paie = string.IsNullOrWhiteSpace(RzComboBox1.Text) ? "Espèce" : RzComboBox1.Text;
        if (isCredit)
            await _clientRepo.AddManualCreditAsync(_selectedClient.Nclient, amt, paie, Edit1.Text, op);
        else
            await _clientRepo.AddPaymentAsync(_selectedClient.Nclient, amt, paie, Edit1.Text, op);

        edt5.Text = "0.00";
        edt6.Text = "0.00";
        Edit1.Text = string.Empty;
        await LoadSelectedClientDetailsAsync();
    }

    private async Task SaveLoyaltySettingsAsync()
    {
        if (_selectedClient == null) return;
        var nmon = ParseDec(AdvLUEdit161.Text);
        var mon = ParseDec(AdvLUEdit1.Text);
        await _clientRepo.SaveLoyaltyCardAsync(_selectedClient.Nclient, nmon, mon, TS1.Checked);
        SuccessMessageForm.ShowMessage("Paramètres de fidélité enregistrés.", this);
        await LoadSelectedClientDetailsAsync();
    }

    private async Task AddClientAsync()
    {
        using var dlg = new ClientEditorForm();
        if (dlg.ShowDialog(this) == DialogResult.OK) await RefreshClientsAsync();
    }

    private async Task EditClientAsync()
    {
        if (_selectedClient == null) return;
        using var dlg = new ClientEditorForm();
        dlg.LoadForEdit(_selectedClient);
        if (dlg.ShowDialog(this) == DialogResult.OK) await RefreshClientsAsync();
    }

    private async Task DeleteClientAsync()
    {
        if (_selectedClient == null) return;
        if (QuestionMessageForm.Ask($"Supprimer le client '{_selectedClient.Raison}' ?", this) != DialogResult.Yes)
            return;
        await _clientRepo.DeleteAsync(_selectedClient.Nclient, SessionService.Instance.CurrentUser?.Nom ?? "ADMIN");
        await RefreshClientsAsync();
    }

    private void SelectAndClose()
    {
        SelectedClient = _selectedClient;
        if (SelectedClient == null) return;
        DialogResult = DialogResult.OK;
        Close();
    }

    private static decimal ParseDec(string s) =>
        decimal.TryParse((s ?? "").Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out var v) ? v : 0m;
}
