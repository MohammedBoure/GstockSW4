#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Pages;

partial class PageLogs
{
    private System.ComponentModel.IContainer? components = null;

    private Panel Panel79 = null!;
    private GlowButton AdvGlowButton85 = null!;
    private GlowButton AdvShapeButton59 = null!;
    private LookupTextBox AdvLUEdit125 = null!;
    private StyledDataGridView DBAdvGrid4 = null!;
    private TextBox Memo10 = null!;
    private GradientLabel GradientLabel605 = null!;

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
        this.BackColor = Color.FromArgb(231, 239, 245);
        this.Size = new Size(1268, 570);
        Panel79 = new Panel();
        Panel79.Name = "Panel79";
        Panel79.Location = new Point(2, 2);
        Panel79.Size = new Size(1264, 566);
        Panel79.Dock = DockStyle.Fill;
        AdvGlowButton85 = new GlowButton();
        AdvGlowButton85.Name = "AdvGlowButton85";
        AdvGlowButton85.Location = new Point(2, 512);
        AdvGlowButton85.Size = new Size(1260, 55);
        AdvGlowButton85.Anchor = AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom;
        AdvGlowButton85.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvGlowButton85.Text = "Supprimer";
        AdvGlowButton85.ForeColor = Color.Black;
        AdvGlowButton85.NormalImage = UiImageStore.Get("img_84585b3aaed8.png");
        AdvGlowButton85.HotImage = UiImageStore.Get("img_90f82b7af216.png");
        AdvGlowButton85.DownImage = UiImageStore.Get("img_90f82b7af216.png");
        AdvGlowButton85.GlyphLayout = ButtonGlyphLayout.Left;
        AdvGlowButton85.BackColorFrom = Color.FromArgb(160, 208, 238);
        AdvGlowButton85.BackColorTo = Color.FromArgb(190, 217, 238);
        AdvGlowButton85.HotColor = Color.FromArgb(45, 152, 218);
        AdvGlowButton85.DownColor = Color.FromArgb(69, 170, 242);
        AdvGlowButton85.BorderColor = Color.FromArgb(190, 217, 238);
        AdvGlowButton85.HotForeColor = Color.White;
        Panel79.Controls.Add(AdvGlowButton85);
        AdvShapeButton59 = new GlowButton();
        AdvShapeButton59.Name = "AdvShapeButton59";
        AdvShapeButton59.Location = new Point(8, 38);
        AdvShapeButton59.Size = new Size(22, 22);
        AdvShapeButton59.Font = UiFontStore.GetFont("Montserrat Alternates Medium", 14.2f, FontStyle.Bold);
        AdvShapeButton59.Text = "";
        AdvShapeButton59.ForeColor = Color.Gray;
        AdvShapeButton59.NormalImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton59.HotImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton59.DownImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton59.DisabledImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton59.GlyphLayout = ButtonGlyphLayout.Left;
        AdvShapeButton59.ImageOnlyMode = true;
        AdvShapeButton59.ShowBorder = false;
        Panel79.Controls.Add(AdvShapeButton59);
        AdvLUEdit125 = new LookupTextBox();
        AdvLUEdit125.Name = "AdvLUEdit125";
        AdvLUEdit125.Location = new Point(2, 38);
        AdvLUEdit125.Size = new Size(1261, 26);
        AdvLUEdit125.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        AdvLUEdit125.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvLUEdit125.Text = "";
        AdvLUEdit125.PlaceholderText = "          RECHERCHE";
        AdvLUEdit125.BackColor = SystemColors.Control;
        AdvLUEdit125.ForeColor = SystemColors.WindowText;
        AdvLUEdit125.CharacterCasing = CharacterCasing.Upper;
        Panel79.Controls.Add(AdvLUEdit125);
        DBAdvGrid4 = new StyledDataGridView();
        DBAdvGrid4.Name = "DBAdvGrid4";
        DBAdvGrid4.Location = new Point(1, 69);
        DBAdvGrid4.Size = new Size(1266, 442);
        DBAdvGrid4.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        DBAdvGrid4.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBAdvGrid4.AddColumn("idp", "LOG", "op", 1262, DataGridViewContentAlignment.MiddleCenter);
        Panel79.Controls.Add(DBAdvGrid4);
        Memo10 = new TextBox();
        Memo10.Name = "Memo10";
        Memo10.Location = new Point(175, 118);
        Memo10.Size = new Size(612, 290);
        Memo10.Multiline = true;
        Memo10.ScrollBars = ScrollBars.Vertical;
        Panel79.Controls.Add(Memo10);
        GradientLabel605 = new GradientLabel();
        GradientLabel605.Name = "GradientLabel605";
        GradientLabel605.Location = new Point(1, 0);
        GradientLabel605.Size = new Size(1261, 30);
        GradientLabel605.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel605.Font = UiFontStore.GetFont("Century Gothic", 12.0f, FontStyle.Bold);
        GradientLabel605.Text = "LOG";
        GradientLabel605.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel605.ColorTo = Color.FromArgb(79, 144, 194);
        GradientLabel605.ForeColor = Color.White;
        GradientLabel605.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel605.GradientStyle = GradientLabelStyle.FullVertical;
        Panel79.Controls.Add(GradientLabel605);
        this.Controls.Add(Panel79);
        this.Name = "PageLogs";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
