using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;
using GStockSW4.Data;
using GStockSW4.Services;

namespace GStockSW4.Views.Forms;

public partial class OperationSelectorForm : Form
{
    public string SelectedAction { get; private set; } = string.Empty;
    public PrintOptions Options { get; private set; } = new();

    public OperationSelectorForm()
    {
        InitializeComponent();
        WireEvents();
    }

    private void WireEvents()
    {
        KeyPreview = true;
        Load += (_, _) =>
        {
            Options = PrintOptions.FromSettings(SessionService.Instance.Settings);
            RefreshOptionButtons();
        };

        a4.Click += async (_, _) => { Options.PaperSize = "A4"; await PersistOptionsAsync(); };
        a5.Click += async (_, _) => { Options.PaperSize = "A5"; await PersistOptionsAsync(); };
        uni.Click += async (_, _) => { Options.ShowUnitColumn = true; await PersistOptionsAsync(); };
        nouni.Click += async (_, _) => { Options.ShowUnitColumn = false; await PersistOptionsAsync(); };
        logo.Click += async (_, _) => { Options.ShowLogo = true; await PersistOptionsAsync(); };
        nologo.Click += async (_, _) => { Options.ShowLogo = false; await PersistOptionsAsync(); };
        FR.Click += async (_, _) => { Options.ArabicMode = false; await PersistOptionsAsync(); };
        AR.Click += async (_, _) => { Options.ArabicMode = true; await PersistOptionsAsync(); };

        pf.Click += (_, _) => SelectActionAndClose("Facture");
        pb.Click += (_, _) => SelectActionAndClose("bon");
        ppreb.Click += (_, _) => SelectActionAndClose("Proforma");
        pavob.Click += (_, _) => SelectActionAndClose("Avoire");
        af.Click += (_, _) => SelectActionAndClose("Apply");
        ab.Click += (_, _) => SelectActionAndClose("Apply");
        AdvShapeButton5.Click += (_, _) => SelectActionAndClose("Delete");
        AdvShapeButton4.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };
        KeyDown += (_, e) => { if (e.KeyCode == Keys.Escape) Close(); };
    }

    private async Task PersistOptionsAsync()
    {
        RefreshOptionButtons();
        var s = SessionService.Instance.Settings;
        if (s == null) return;
        s.Paper = Options.PaperSize;
        s.Uni = Options.ShowUnitColumn ? "Unité" : "No Unité";
        s.Logo = Options.ShowLogo ? "Oui" : "Non";
        s.Arfr = Options.ArabicMode;
        try { await new SettingsRepository().SaveSettingsAsync(s); }
        catch { }
    }

    private void RefreshOptionButtons()
    {
        Highlight(a4, Options.PaperSize.Equals("A4", StringComparison.OrdinalIgnoreCase));
        Highlight(a5, Options.PaperSize.Equals("A5", StringComparison.OrdinalIgnoreCase));
        Highlight(uni, Options.ShowUnitColumn);
        Highlight(nouni, !Options.ShowUnitColumn);
        Highlight(logo, Options.ShowLogo);
        Highlight(nologo, !Options.ShowLogo);
        Highlight(FR, !Options.ArabicMode);
        Highlight(AR, Options.ArabicMode);
    }

    private static void Highlight(GlowButton btn, bool active)
    {
        btn.BackColorFrom = active ? Color.FromArgb(45, 152, 218) : Color.FromArgb(225, 232, 240);
        btn.BackColorTo = btn.BackColorFrom;
        btn.ForeColor = active ? Color.White : Color.Black;
    }

    private void SelectActionAndClose(string action)
    {
        SelectedAction = action;
        DialogResult = DialogResult.OK;
        Close();
    }
}
