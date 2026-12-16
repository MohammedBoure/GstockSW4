#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class SoldProductsSummaryForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvShapeButton4 = null!;
    private LookupTextBox AdvLUEdit103 = null!;
    private StyledDataGridView DBGrid4 = null!;
    private LookupTextBox AdvLUEdit102 = null!;
    private LookupTextBox AdvLUEdit101 = null!;
    private GradientLabel GradientLabel224 = null!;
    private GradientLabel GradientLabel1 = null!;
    private GradientLabel GradientLabel571 = null!;
    private GradientLabel GradientLabel59 = null!;
    private GradientLabel GradientLabel576 = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.SuspendLayout();
        this.AutoScaleMode = AutoScaleMode.None;
        this.BackColor = SystemColors.Control;
        this.ClientSize = new Size(1107, 665);
        AdvShapeButton4 = new GlowButton();
        AdvShapeButton4.Name = "AdvShapeButton4";
        AdvShapeButton4.Location = new Point(964, 606);
        AdvShapeButton4.Size = new Size(120, 50);
        AdvShapeButton4.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        AdvShapeButton4.Text = "Quitter";
        AdvShapeButton4.ForeColor = Color.White;
        AdvShapeButton4.NormalImage = UiImageStore.Get("img_d136cb3635d4.png");
        AdvShapeButton4.HotImage = UiImageStore.Get("img_d136cb3635d4.png");
        AdvShapeButton4.DownImage = UiImageStore.Get("img_d136cb3635d4.png");
        AdvShapeButton4.GlyphLayout = ButtonGlyphLayout.Left;
        AdvShapeButton4.BackColorFrom = Color.FromArgb(250, 82, 82);
        AdvShapeButton4.BackColorTo = Color.FromArgb(179, 57, 57);
        AdvShapeButton4.HotColor = Color.FromArgb(45, 152, 218);
        AdvShapeButton4.DownColor = Color.FromArgb(69, 170, 242);
        AdvShapeButton4.BorderColor = Color.FromArgb(250, 82, 82);
        AdvShapeButton4.HotForeColor = Color.White;
        this.Controls.Add(AdvShapeButton4);
        AdvLUEdit103 = new LookupTextBox();
        AdvLUEdit103.Name = "AdvLUEdit103";
        AdvLUEdit103.Location = new Point(585, 600);
        AdvLUEdit103.Size = new Size(200, 28);
        AdvLUEdit103.Anchor = AnchorStyles.Bottom;
        AdvLUEdit103.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        AdvLUEdit103.Text = "0";
        AdvLUEdit103.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit103.BackColor = SystemColors.Control;
        AdvLUEdit103.ForeColor = Color.Black;
        AdvLUEdit103.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit103);
        DBGrid4 = new StyledDataGridView();
        DBGrid4.Name = "DBGrid4";
        DBGrid4.Location = new Point(0, 56);
        DBGrid4.Size = new Size(1106, 537);
        DBGrid4.Anchor = AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        DBGrid4.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid4.AddColumn("idp", "No.", "nbr", 80, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Désignation", "nomp", 428, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Mesure", "unim", 64, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Langueur", "lan", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Largeur", "lar", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Unité", "uni", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "", "", 20, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Quantité", "qv", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Unité 2", "uv", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Prix", "pv", 120, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Montant", "mont", 120, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid4);
        AdvLUEdit102 = new LookupTextBox();
        AdvLUEdit102.Name = "AdvLUEdit102";
        AdvLUEdit102.Location = new Point(320, 600);
        AdvLUEdit102.Size = new Size(200, 28);
        AdvLUEdit102.Anchor = AnchorStyles.Bottom;
        AdvLUEdit102.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        AdvLUEdit102.Text = "";
        AdvLUEdit102.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit102.BackColor = SystemColors.Control;
        AdvLUEdit102.ForeColor = Color.Black;
        AdvLUEdit102.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit102);
        AdvLUEdit101 = new LookupTextBox();
        AdvLUEdit101.Name = "AdvLUEdit101";
        AdvLUEdit101.Location = new Point(70, 600);
        AdvLUEdit101.Size = new Size(200, 28);
        AdvLUEdit101.Anchor = AnchorStyles.Bottom;
        AdvLUEdit101.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        AdvLUEdit101.Text = "";
        AdvLUEdit101.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit101.BackColor = SystemColors.Control;
        AdvLUEdit101.ForeColor = Color.Black;
        AdvLUEdit101.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit101);
        GradientLabel224 = new GradientLabel();
        GradientLabel224.Name = "GradientLabel224";
        GradientLabel224.Location = new Point(0, 0);
        GradientLabel224.Size = new Size(1107, 10);
        GradientLabel224.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel224.Font = UiFontStore.GetFont("Century Gothic", 12.0f, FontStyle.Bold);
        GradientLabel224.Text = "";
        GradientLabel224.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel224.ColorTo = Color.FromArgb(79, 144, 194);
        GradientLabel224.ForeColor = Color.White;
        GradientLabel224.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel224.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel224);
        GradientLabel1 = new GradientLabel();
        GradientLabel1.Name = "GradientLabel1";
        GradientLabel1.Location = new Point(0, 15);
        GradientLabel1.Size = new Size(1106, 35);
        GradientLabel1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel1.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel1.Text = "    Produits Vendu    ";
        GradientLabel1.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel1.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel1.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel1.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel1);
        GradientLabel571 = new GradientLabel();
        GradientLabel571.Name = "GradientLabel571";
        GradientLabel571.Location = new Point(585, 632);
        GradientLabel571.Size = new Size(200, 26);
        GradientLabel571.Anchor = AnchorStyles.Bottom;
        GradientLabel571.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        GradientLabel571.Text = "Montant Total";
        GradientLabel571.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel571.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel571.ForeColor = Color.Black;
        GradientLabel571.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel571.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel571.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel571);
        GradientLabel59 = new GradientLabel();
        GradientLabel59.Name = "GradientLabel59";
        GradientLabel59.Location = new Point(324, 632);
        GradientLabel59.Size = new Size(200, 26);
        GradientLabel59.Anchor = AnchorStyles.Bottom;
        GradientLabel59.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        GradientLabel59.Text = "Nbr de Produits";
        GradientLabel59.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel59.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel59.ForeColor = Color.Black;
        GradientLabel59.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel59.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel59.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel59);
        GradientLabel576 = new GradientLabel();
        GradientLabel576.Name = "GradientLabel576";
        GradientLabel576.Location = new Point(70, 632);
        GradientLabel576.Size = new Size(200, 26);
        GradientLabel576.Anchor = AnchorStyles.Bottom;
        GradientLabel576.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        GradientLabel576.Text = "Sruface Total";
        GradientLabel576.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel576.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel576.ForeColor = Color.Black;
        GradientLabel576.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel576.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel576.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel576);
        this.Text = "SoldProductsSummaryForm";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "SoldProductsSummaryForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
