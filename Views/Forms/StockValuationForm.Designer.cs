#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class StockValuationForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvMetroButton2 = null!;
    private GlowButton Button1 = null!;
    private GradientLabel GradientLabel4 = null!;
    private GradientLabel GradientLabel3 = null!;
    private GradientLabel GradientLabel45 = null!;
    private GradientLabel GradientLabel2 = null!;
    private GradientLabel GradientLabel1 = null!;
    private GradientLabel Lbl7 = null!;
    private GradientLabel GradientLabel190 = null!;
    private GradientLabel GradientLabel5 = null!;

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
        this.ClientSize = new Size(803, 464);
        AdvMetroButton2 = new GlowButton();
        AdvMetroButton2.Name = "AdvMetroButton2";
        AdvMetroButton2.Location = new Point(772, 8);
        AdvMetroButton2.Size = new Size(31, 35);
        AdvMetroButton2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdvMetroButton2.Text = "";
        AdvMetroButton2.ForeColor = SystemColors.WindowText;
        AdvMetroButton2.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton2.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton2);
        Button1 = new GlowButton();
        Button1.Name = "Button1";
        Button1.Location = new Point(0, 405);
        Button1.Size = new Size(802, 59);
        Button1.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        Button1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        Button1.Text = "Retour";
        Button1.ForeColor = SystemColors.WindowText;
        Button1.NormalImage = UiImageStore.Get("img_02d46b2a90ce.png");
        Button1.GlyphLayout = ButtonGlyphLayout.Left;
        Button1.BackColorFrom = Color.FromArgb(190, 217, 238);
        Button1.BackColorTo = Color.FromArgb(160, 208, 238);
        Button1.HotColor = Color.FromArgb(45, 152, 218);
        Button1.DownColor = Color.FromArgb(69, 170, 242);
        Button1.BorderColor = Color.FromArgb(190, 217, 238);
        Button1.HotForeColor = Color.White;
        this.Controls.Add(Button1);
        GradientLabel4 = new GradientLabel();
        GradientLabel4.Name = "GradientLabel4";
        GradientLabel4.Location = new Point(1, 300);
        GradientLabel4.Size = new Size(290, 45);
        GradientLabel4.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel4.Text = "Montant du stock en prix de Détail";
        GradientLabel4.ColorFrom = Color.FromArgb(69, 170, 242);
        GradientLabel4.ColorTo = Color.FromArgb(190, 217, 238);
        GradientLabel4.ForeColor = Color.Black;
        GradientLabel4.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel4.GradientStyle = GradientLabelStyle.BottomLine;
        this.Controls.Add(GradientLabel4);
        GradientLabel3 = new GradientLabel();
        GradientLabel3.Name = "GradientLabel3";
        GradientLabel3.Location = new Point(1, 200);
        GradientLabel3.Size = new Size(290, 45);
        GradientLabel3.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel3.Text = "Montant du stock en prix de Gros";
        GradientLabel3.ColorFrom = Color.FromArgb(69, 170, 242);
        GradientLabel3.ColorTo = Color.FromArgb(190, 217, 238);
        GradientLabel3.ForeColor = Color.Black;
        GradientLabel3.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel3.GradientStyle = GradientLabelStyle.BottomLine;
        this.Controls.Add(GradientLabel3);
        GradientLabel45 = new GradientLabel();
        GradientLabel45.Name = "GradientLabel45";
        GradientLabel45.Location = new Point(1, 100);
        GradientLabel45.Size = new Size(290, 45);
        GradientLabel45.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel45.Text = "Montant du stock en prix d'Achat";
        GradientLabel45.ColorFrom = Color.FromArgb(69, 170, 242);
        GradientLabel45.ColorTo = Color.FromArgb(190, 217, 238);
        GradientLabel45.ForeColor = Color.Black;
        GradientLabel45.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel45.GradientStyle = GradientLabelStyle.BottomLine;
        this.Controls.Add(GradientLabel45);
        GradientLabel2 = new GradientLabel();
        GradientLabel2.Name = "GradientLabel2";
        GradientLabel2.Location = new Point(295, 300);
        GradientLabel2.Size = new Size(500, 45);
        GradientLabel2.Font = UiFontStore.GetFont("Arial", 15.8f, FontStyle.Bold);
        GradientLabel2.Text = "0.00 DA";
        GradientLabel2.ColorFrom = Color.FromArgb(69, 170, 242);
        GradientLabel2.ColorTo = Color.FromArgb(69, 170, 242);
        GradientLabel2.ForeColor = Color.Black;
        GradientLabel2.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel2.GradientStyle = GradientLabelStyle.BottomLine;
        this.Controls.Add(GradientLabel2);
        GradientLabel1 = new GradientLabel();
        GradientLabel1.Name = "GradientLabel1";
        GradientLabel1.Location = new Point(295, 200);
        GradientLabel1.Size = new Size(500, 45);
        GradientLabel1.Font = UiFontStore.GetFont("Arial", 15.8f, FontStyle.Bold);
        GradientLabel1.Text = "0.00 DA";
        GradientLabel1.ColorFrom = Color.FromArgb(69, 170, 242);
        GradientLabel1.ColorTo = Color.FromArgb(69, 170, 242);
        GradientLabel1.ForeColor = Color.Black;
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.BottomLine;
        this.Controls.Add(GradientLabel1);
        Lbl7 = new GradientLabel();
        Lbl7.Name = "Lbl7";
        Lbl7.Location = new Point(295, 100);
        Lbl7.Size = new Size(500, 45);
        Lbl7.Font = UiFontStore.GetFont("Arial", 15.8f, FontStyle.Bold);
        Lbl7.Text = "0.00 DA";
        Lbl7.ColorFrom = Color.FromArgb(69, 170, 242);
        Lbl7.ColorTo = Color.FromArgb(69, 170, 242);
        Lbl7.ForeColor = Color.Black;
        Lbl7.TextAlign = ContentAlignment.MiddleCenter;
        Lbl7.GradientStyle = GradientLabelStyle.BottomLine;
        this.Controls.Add(Lbl7);
        GradientLabel190 = new GradientLabel();
        GradientLabel190.Name = "GradientLabel190";
        GradientLabel190.Location = new Point(0, 0);
        GradientLabel190.Size = new Size(803, 10);
        GradientLabel190.Dock = DockStyle.Top;
        GradientLabel190.Font = UiFontStore.GetFont("Century Gothic", 14.2f, FontStyle.Bold);
        GradientLabel190.Text = "";
        GradientLabel190.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel190.ColorTo = Color.FromArgb(79, 144, 194);
        GradientLabel190.ForeColor = Color.White;
        GradientLabel190.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel190.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel190);
        GradientLabel5 = new GradientLabel();
        GradientLabel5.Name = "GradientLabel5";
        GradientLabel5.Location = new Point(0, 10);
        GradientLabel5.Size = new Size(803, 35);
        GradientLabel5.Dock = DockStyle.Top;
        GradientLabel5.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel5.Text = "    Montant Total Du Stock    ";
        GradientLabel5.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel5.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel5.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel5.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel5.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel5.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel5);
        this.Text = "Stock";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Opacity = 0.9;
        this.Name = "StockValuationForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
