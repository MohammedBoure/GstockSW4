using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class LoginForm : Form
{
    private readonly AccountRepository _accountRepo = new();
    private bool _exitMode;

    public LoginForm()
    {
        InitializeComponent();
        WireEvents();
        ConfigureAuthMode();
    }

    private void ConfigureAuthMode()
    {
        _exitMode = false;
        GroupBox1.Visible = true;
        GroupBox2.Visible = false;
        Label7.Visible = false;
        Edit4.UseSystemPasswordChar = true;
        Edit3.Text = SessionService.Instance.CurrentUser?.Nom ?? string.Empty;
        Edit4.Text = string.Empty;
    }

    private void ConfigureExitMode()
    {
        _exitMode = true;
        GroupBox1.Visible = false;
        GroupBox2.Visible = true;
        Label1.Visible = false;
        Label2.Visible = false;
        Label3.Visible = false;
        Image1.Visible = false;
        Image2.Visible = false;
        Edit1.Visible = false;
        Edit2.Visible = false;
        BitBtn1.Visible = false;
        Label4.Visible = true;
        Button1.Visible = true;
        Button2.Visible = true;
        Text = "Quitter";
    }

    private void WireEvents()
    {
        StartPosition = FormStartPosition.CenterParent;
        KeyPreview = true;

        BitBtn2.Click += async (_, _) => await TryAuthenticateAsync();
        Edit4.KeyDown += async (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                await TryAuthenticateAsync();
            }
        };

        Button1.Click += (_, _) =>
        {
            DialogResult = DialogResult.Yes;
            Close();
        };
        Button2.Click += (_, _) =>
        {
            DialogResult = DialogResult.No;
            Close();
        };

        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Escape)
            {
                DialogResult = _exitMode ? DialogResult.No : DialogResult.Cancel;
                Close();
            }
        };
    }

    private async Task TryAuthenticateAsync()
    {
        Label7.Visible = false;
        try
        {
            var user = await _accountRepo.AuthenticateAsync(Edit3.Text, Edit4.Text);
            if (user == null)
            {
                Label7.Visible = true;
                Edit4.Text = string.Empty;
                Edit4.Focus();
                return;
            }

            await SessionService.Instance.SignInAsync(user);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            Label7.Text = ex.Message;
            Label7.Visible = true;
        }
    }

    public static DialogResult ShowExitConfirmation(IWin32Window? owner = null)
    {
        using var dlg = new LoginForm();
        dlg.ConfigureExitMode();
        return owner != null ? dlg.ShowDialog(owner) : dlg.ShowDialog();
    }
}
