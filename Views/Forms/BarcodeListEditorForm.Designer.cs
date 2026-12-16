#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class BarcodeListEditorForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton BitBtn2 = null!;
    private GlowButton BitBtn1 = null!;
    private LookupTextBox Edit1 = null!;
    private StyledDataGridView DBGrid2 = null!;
    private GradientLabel GradientLabel1 = null!;
    private GradientLabel GradientLabel10 = null!;
    private GradientLabel desilab = null!;
    private GlowButton AdvShapeButton4 = null!;
    private GradientLabel Label1 = null!;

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
        this.ClientSize = new Size(333, 582);
        BitBtn2 = new GlowButton();
        BitBtn2.Name = "BitBtn2";
        BitBtn2.Location = new Point(165, 173);
        BitBtn2.Size = new Size(166, 50);
        BitBtn2.Enabled = false;
        BitBtn2.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        BitBtn2.Text = "Supprimer";
        BitBtn2.ForeColor = Color.White;
        BitBtn2.NormalImage = UiImageStore.Get("img_80e47ddc6c5d.png");
        BitBtn2.HotImage = UiImageStore.Get("img_80e47ddc6c5d.png");
        BitBtn2.DownImage = UiImageStore.Get("img_80e47ddc6c5d.png");
        BitBtn2.GlyphLayout = ButtonGlyphLayout.Left;
        BitBtn2.BackColorFrom = Color.FromArgb(255, 124, 124);
        BitBtn2.BackColorTo = Color.FromArgb(255, 104, 104);
        BitBtn2.HotColor = Color.FromArgb(45, 152, 218);
        BitBtn2.DownColor = Color.FromArgb(69, 170, 242);
        BitBtn2.BorderColor = Color.FromArgb(255, 124, 124);
        BitBtn2.HotForeColor = Color.White;
        this.Controls.Add(BitBtn2);
        BitBtn1 = new GlowButton();
        BitBtn1.Name = "BitBtn1";
        BitBtn1.Location = new Point(1, 173);
        BitBtn1.Size = new Size(162, 50);
        BitBtn1.Enabled = false;
        BitBtn1.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        BitBtn1.Text = "Ajouter";
        BitBtn1.ForeColor = SystemColors.WindowText;
        BitBtn1.NormalImage = UiImageStore.Get("img_70bf7b1d7224.png");
        BitBtn1.HotImage = UiImageStore.Get("img_e0e52e040ed5.png");
        BitBtn1.DownImage = UiImageStore.Get("img_e0e52e040ed5.png");
        BitBtn1.DisabledImage = UiImageStore.Get("img_e0e52e040ed5.png");
        BitBtn1.GlyphLayout = ButtonGlyphLayout.Left;
        BitBtn1.BackColorFrom = Color.FromArgb(190, 217, 238);
        BitBtn1.BackColorTo = Color.FromArgb(160, 208, 238);
        BitBtn1.HotColor = Color.FromArgb(45, 152, 218);
        BitBtn1.DownColor = Color.FromArgb(69, 170, 242);
        BitBtn1.BorderColor = Color.FromArgb(190, 217, 238);
        BitBtn1.HotForeColor = Color.White;
        this.Controls.Add(BitBtn1);
        Edit1 = new LookupTextBox();
        Edit1.Name = "Edit1";
        Edit1.Location = new Point(0, 137);
        Edit1.Size = new Size(330, 26);
        Edit1.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        Edit1.Text = "";
        Edit1.BackColor = SystemColors.Control;
        Edit1.ForeColor = Color.Black;
        Edit1.CharacterCasing = CharacterCasing.Upper;
        Edit1.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(Edit1);
        DBGrid2 = new StyledDataGridView();
        DBGrid2.Name = "DBGrid2";
        DBGrid2.Location = new Point(1, 225);
        DBGrid2.Size = new Size(332, 306);
        DBGrid2.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid2.AddColumn("idp", "Code à Barre", "codeb", 328, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid2);
        GradientLabel1 = new GradientLabel();
        GradientLabel1.Name = "GradientLabel1";
        GradientLabel1.Location = new Point(104, 105);
        GradientLabel1.Size = new Size(125, 26);
        GradientLabel1.Anchor = AnchorStyles.Top;
        GradientLabel1.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        GradientLabel1.Text = "Code à Barre";
        GradientLabel1.ColorFrom = Color.FromArgb(94, 153, 194);
        GradientLabel1.ColorTo = Color.FromArgb(94, 153, 194);
        GradientLabel1.ForeColor = Color.Black;
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel1.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel1);
        GradientLabel10 = new GradientLabel();
        GradientLabel10.Name = "GradientLabel10";
        GradientLabel10.Location = new Point(104, 36);
        GradientLabel10.Size = new Size(125, 26);
        GradientLabel10.Anchor = AnchorStyles.Top;
        GradientLabel10.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        GradientLabel10.Text = "Désignation";
        GradientLabel10.ColorFrom = Color.FromArgb(94, 153, 194);
        GradientLabel10.ColorTo = Color.FromArgb(94, 153, 194);
        GradientLabel10.ForeColor = Color.Black;
        GradientLabel10.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel10.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel10.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel10);
        desilab = new GradientLabel();
        desilab.Name = "desilab";
        desilab.Location = new Point(1, 67);
        desilab.Size = new Size(329, 26);
        desilab.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        desilab.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        desilab.Text = "------";
        desilab.ColorFrom = Color.FromArgb(94, 153, 194);
        desilab.ColorTo = Color.FromArgb(94, 153, 194);
        desilab.ForeColor = Color.Black;
        desilab.TextAlign = ContentAlignment.MiddleCenter;
        desilab.GradientStyle = GradientLabelStyle.BottomLine;
        desilab.IsTransparentBackground = true;
        this.Controls.Add(desilab);
        AdvShapeButton4 = new GlowButton();
        AdvShapeButton4.Name = "AdvShapeButton4";
        AdvShapeButton4.Location = new Point(0, 532);
        AdvShapeButton4.Size = new Size(333, 50);
        AdvShapeButton4.Dock = DockStyle.Bottom;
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
        Label1 = new GradientLabel();
        Label1.Name = "Label1";
        Label1.Location = new Point(0, 0);
        Label1.Size = new Size(333, 35);
        Label1.Dock = DockStyle.Top;
        Label1.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        Label1.Text = "    Code à Barre    ";
        Label1.ColorFrom = Color.FromArgb(21, 98, 163);
        Label1.ColorTo = Color.FromArgb(21, 98, 163);
        Label1.ForeColor = Color.FromArgb(21, 98, 163);
        Label1.TextAlign = ContentAlignment.MiddleCenter;
        Label1.GradientStyle = GradientLabelStyle.CenterLine;
        Label1.IsTransparentBackground = true;
        this.Controls.Add(Label1);
        this.Text = "BarcodeListEditorForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "BarcodeListEditorForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
