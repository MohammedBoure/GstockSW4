#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class DocumentTypeSelectorForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvShapeButton4 = null!;
    private GlowButton pa = null!;
    private GlowButton pp = null!;
    private GlowButton pb = null!;
    private GlowButton pf = null!;
    private GradientLabel GradientLabel224 = null!;
    private GradientLabel GradientLabel1 = null!;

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
        this.ClientSize = new Size(789, 160);
        AdvShapeButton4 = new GlowButton();
        AdvShapeButton4.Name = "AdvShapeButton4";
        AdvShapeButton4.Location = new Point(651, 80);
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
        pa = new GlowButton();
        pa.Name = "pa";
        pa.Location = new Point(497, 80);
        pa.Size = new Size(120, 50);
        pa.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        pa.Text = "Avoire";
        pa.ForeColor = SystemColors.WindowText;
        pa.NormalImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pa.HotImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pa.DownImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pa.GlyphLayout = ButtonGlyphLayout.Left;
        pa.BackColorFrom = Color.FromArgb(190, 217, 238);
        pa.BackColorTo = Color.FromArgb(160, 208, 238);
        pa.HotColor = Color.FromArgb(45, 152, 218);
        pa.DownColor = Color.FromArgb(69, 170, 242);
        pa.BorderColor = Color.FromArgb(190, 217, 238);
        pa.HotForeColor = Color.White;
        this.Controls.Add(pa);
        pp = new GlowButton();
        pp.Name = "pp";
        pp.Location = new Point(337, 80);
        pp.Size = new Size(120, 50);
        pp.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        pp.Text = "Proformat";
        pp.ForeColor = SystemColors.WindowText;
        pp.NormalImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pp.HotImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pp.DownImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pp.GlyphLayout = ButtonGlyphLayout.Left;
        pp.BackColorFrom = Color.FromArgb(190, 217, 238);
        pp.BackColorTo = Color.FromArgb(160, 208, 238);
        pp.HotColor = Color.FromArgb(45, 152, 218);
        pp.DownColor = Color.FromArgb(69, 170, 242);
        pp.BorderColor = Color.FromArgb(190, 217, 238);
        pp.HotForeColor = Color.White;
        this.Controls.Add(pp);
        pb = new GlowButton();
        pb.Name = "pb";
        pb.Location = new Point(176, 80);
        pb.Size = new Size(120, 50);
        pb.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        pb.Text = "Bon";
        pb.ForeColor = SystemColors.WindowText;
        pb.NormalImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pb.HotImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pb.DownImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pb.GlyphLayout = ButtonGlyphLayout.Left;
        pb.BackColorFrom = Color.FromArgb(190, 217, 238);
        pb.BackColorTo = Color.FromArgb(160, 208, 238);
        pb.HotColor = Color.FromArgb(45, 152, 218);
        pb.DownColor = Color.FromArgb(69, 170, 242);
        pb.BorderColor = Color.FromArgb(190, 217, 238);
        pb.HotForeColor = Color.White;
        this.Controls.Add(pb);
        pf = new GlowButton();
        pf.Name = "pf";
        pf.Location = new Point(16, 80);
        pf.Size = new Size(120, 50);
        pf.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        pf.Text = "Facture";
        pf.ForeColor = SystemColors.WindowText;
        pf.NormalImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pf.HotImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pf.DisabledImage = UiImageStore.Get("img_1c8b53c1811c.png");
        pf.GlyphLayout = ButtonGlyphLayout.Left;
        pf.BackColorFrom = Color.FromArgb(190, 217, 238);
        pf.BackColorTo = Color.FromArgb(160, 208, 238);
        pf.HotColor = Color.FromArgb(45, 152, 218);
        pf.DownColor = Color.FromArgb(69, 170, 242);
        pf.BorderColor = Color.FromArgb(190, 217, 238);
        pf.HotForeColor = Color.White;
        this.Controls.Add(pf);
        GradientLabel224 = new GradientLabel();
        GradientLabel224.Name = "GradientLabel224";
        GradientLabel224.Location = new Point(0, 0);
        GradientLabel224.Size = new Size(789, 10);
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
        GradientLabel1.Size = new Size(789, 35);
        GradientLabel1.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel1.Text = "    Chosir une Opération    ";
        GradientLabel1.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel1.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel1.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel1.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel1);
        this.Text = "DocumentTypeSelectorForm";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "DocumentTypeSelectorForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
