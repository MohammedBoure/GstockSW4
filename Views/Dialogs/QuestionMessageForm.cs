using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Services;

namespace GStockSW4.Views.Dialogs;

public partial class QuestionMessageForm : Form
{
    public QuestionMessageForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        BTNOUI.Click += (_, _) =>
        {
            DialogResult = DialogResult.Yes;
            Close();
        };
        BTNNON.Click += (_, _) =>
        {
            DialogResult = DialogResult.No;
            Close();
        };
        KeyPreview = true;
        KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                DialogResult = DialogResult.Yes;
                Close();
            }
            else if (e.KeyCode == Keys.Escape)
            {
                DialogResult = DialogResult.No;
                Close();
            }
        };
    }

    public static DialogResult Ask(string question, IWin32Window? owner = null)
    {
        using var dlg = new QuestionMessageForm();
        dlg.TEXTCAP.Text = question;
        dlg.anul.Visible = false;
        dlg.erro.Visible = false;
        dlg.remv.Visible = false;
        dlg.delt.Visible = false;
        dlg.ques.Visible = true;
        return owner != null ? dlg.ShowDialog(owner) : dlg.ShowDialog();
    }
}
