#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class FavoritesBarForm
{
    private System.ComponentModel.IContainer? components = null;

    private Panel Panel6 = null!;
    private GlowButton AdvMetroButton1 = null!;
    private LookupTextBox Edit1 = null!;
    private Panel RzFlowPanel1 = null!;
    private GlowButton GradientLabel10 = null!;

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
        this.ClientSize = new Size(516, 204);
        Panel6 = new Panel();
        Panel6.Name = "Panel6";
        Panel6.Location = new Point(0, 0);
        Panel6.Size = new Size(516, 204);
        Panel6.Dock = DockStyle.Fill;
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(485, 5);
        AdvMetroButton1.Size = new Size(24, 24);
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        Panel6.Controls.Add(AdvMetroButton1);
        Edit1 = new LookupTextBox();
        Edit1.Name = "Edit1";
        Edit1.Location = new Point(25, 0);
        Edit1.Size = new Size(121, 21);
        Edit1.Visible = false;
        Edit1.Text = "";
        Edit1.ForeColor = SystemColors.WindowText;
        Edit1.ReadOnly = true;
        Panel6.Controls.Add(Edit1);
        RzFlowPanel1 = new Panel();
        RzFlowPanel1.Name = "RzFlowPanel1";
        RzFlowPanel1.Location = new Point(0, 35);
        RzFlowPanel1.Size = new Size(516, 169);
        RzFlowPanel1.Dock = DockStyle.Fill;
        Panel6.Controls.Add(RzFlowPanel1);
        GradientLabel10 = new GlowButton();
        GradientLabel10.Name = "GradientLabel10";
        GradientLabel10.Location = new Point(0, 0);
        GradientLabel10.Size = new Size(516, 35);
        GradientLabel10.Dock = DockStyle.Top;
        GradientLabel10.Font = UiFontStore.GetFont("Century Gothic", 9.8f, FontStyle.Bold);
        GradientLabel10.Text = "Favoris";
        GradientLabel10.ForeColor = Color.White;
        GradientLabel10.NormalImage = UiImageStore.Get("img_bb23a69e3b7e.png");
        GradientLabel10.HotImage = UiImageStore.Get("img_bb23a69e3b7e.png");
        GradientLabel10.DownImage = UiImageStore.Get("img_7dce0d1eac68.png");
        GradientLabel10.DisabledImage = UiImageStore.Get("img_bb23a69e3b7e.png");
        GradientLabel10.GlyphLayout = ButtonGlyphLayout.Left;
        GradientLabel10.BackColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel10.BackColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel10.HotColor = Color.FromArgb(222, 217, 238);
        GradientLabel10.DownColor = Color.FromArgb(69, 170, 242);
        GradientLabel10.BorderColor = Color.FromArgb(190, 217, 238);
        GradientLabel10.HotForeColor = Color.White;
        Panel6.Controls.Add(GradientLabel10);
        this.Controls.Add(Panel6);
        this.Text = "Form55";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "FavoritesBarForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
