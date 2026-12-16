#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class ReturnSlipListForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvMetroButton1 = null!;
    private GlowButton AdvShapeButton4 = null!;
    private GlowButton AdvShapeButton58 = null!;
    private GlowButton BitBtn3 = null!;
    private LookupTextBox Edit1 = null!;
    private StyledDataGridView DBGrid1 = null!;
    private LookupTextBox AdvLUEdit9 = null!;
    private TextBox Memo1 = null!;
    private GradientLabel GradientLabel1 = null!;
    private GradientLabel GradientLabel190 = null!;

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
        this.ClientSize = new Size(731, 700);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(701, 15);
        AdvMetroButton1.Size = new Size(29, 35);
        AdvMetroButton1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        AdvShapeButton4 = new GlowButton();
        AdvShapeButton4.Name = "AdvShapeButton4";
        AdvShapeButton4.Location = new Point(531, 650);
        AdvShapeButton4.Size = new Size(199, 50);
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
        AdvShapeButton58 = new GlowButton();
        AdvShapeButton58.Name = "AdvShapeButton58";
        AdvShapeButton58.Location = new Point(9, 55);
        AdvShapeButton58.Size = new Size(22, 22);
        AdvShapeButton58.Font = UiFontStore.GetFont("Montserrat Alternates Medium", 14.2f, FontStyle.Bold);
        AdvShapeButton58.Text = "";
        AdvShapeButton58.ForeColor = Color.Gray;
        AdvShapeButton58.NormalImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton58.HotImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton58.DownImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton58.DisabledImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton58.GlyphLayout = ButtonGlyphLayout.Left;
        AdvShapeButton58.ImageOnlyMode = true;
        AdvShapeButton58.ShowBorder = false;
        this.Controls.Add(AdvShapeButton58);
        BitBtn3 = new GlowButton();
        BitBtn3.Name = "BitBtn3";
        BitBtn3.Location = new Point(1, 650);
        BitBtn3.Size = new Size(529, 50);
        BitBtn3.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        BitBtn3.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        BitBtn3.Text = "Sélectionner";
        BitBtn3.ForeColor = Color.Black;
        BitBtn3.NormalImage = UiImageStore.Get("img_a2c837be9fe3.png");
        BitBtn3.HotImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BitBtn3.DownImage = UiImageStore.Get("img_f2cf98afaa31.png");
        BitBtn3.GlyphLayout = ButtonGlyphLayout.Left;
        BitBtn3.BackColorFrom = Color.FromArgb(190, 217, 238);
        BitBtn3.BackColorTo = Color.FromArgb(160, 208, 238);
        BitBtn3.HotColor = Color.FromArgb(45, 152, 218);
        BitBtn3.DownColor = Color.FromArgb(69, 170, 242);
        BitBtn3.BorderColor = Color.FromArgb(190, 217, 238);
        BitBtn3.HotForeColor = Color.White;
        this.Controls.Add(BitBtn3);
        Edit1 = new LookupTextBox();
        Edit1.Name = "Edit1";
        Edit1.Location = new Point(37, 55);
        Edit1.Size = new Size(693, 26);
        Edit1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        Edit1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        Edit1.Text = "";
        Edit1.PlaceholderText = "RECHERCHE";
        Edit1.BackColor = SystemColors.Control;
        Edit1.ForeColor = SystemColors.WindowText;
        Edit1.CharacterCasing = CharacterCasing.Upper;
        this.Controls.Add(Edit1);
        DBGrid1 = new StyledDataGridView();
        DBGrid1.Name = "DBGrid1";
        DBGrid1.Location = new Point(0, 85);
        DBGrid1.Size = new Size(731, 564);
        DBGrid1.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid1.AddColumn("", "No. Bon", "nmr_fc", 100, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Chauffeur", "driver", 194, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Vendeur", "seller", 194, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Date de retour", "date_fr", 120, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Heure", "timr", 120, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid1);
        AdvLUEdit9 = new LookupTextBox();
        AdvLUEdit9.Name = "AdvLUEdit9";
        AdvLUEdit9.Location = new Point(0, 55);
        AdvLUEdit9.Size = new Size(38, 26);
        AdvLUEdit9.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvLUEdit9.Text = "";
        AdvLUEdit9.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit9.BackColor = SystemColors.Control;
        AdvLUEdit9.ForeColor = Color.Black;
        AdvLUEdit9.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit9);
        Memo1 = new TextBox();
        Memo1.Name = "Memo1";
        Memo1.Location = new Point(96, 216);
        Memo1.Size = new Size(482, 305);
        Memo1.Visible = false;
        Memo1.Multiline = true;
        Memo1.ScrollBars = ScrollBars.Vertical;
        this.Controls.Add(Memo1);
        GradientLabel1 = new GradientLabel();
        GradientLabel1.Name = "GradientLabel1";
        GradientLabel1.Location = new Point(0, 15);
        GradientLabel1.Size = new Size(700, 35);
        GradientLabel1.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel1.Text = "    Liste des Bons de Retour    ";
        GradientLabel1.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel1.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel1.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel1.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel1);
        GradientLabel190 = new GradientLabel();
        GradientLabel190.Name = "GradientLabel190";
        GradientLabel190.Location = new Point(0, 0);
        GradientLabel190.Size = new Size(731, 10);
        GradientLabel190.Dock = DockStyle.Top;
        GradientLabel190.Font = UiFontStore.GetFont("Century Gothic", 14.2f, FontStyle.Bold);
        GradientLabel190.Text = "";
        GradientLabel190.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel190.ColorTo = Color.FromArgb(79, 144, 194);
        GradientLabel190.ForeColor = Color.White;
        GradientLabel190.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel190.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel190);
        this.Text = "Liste des Bons de Retour";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "ReturnSlipListForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
