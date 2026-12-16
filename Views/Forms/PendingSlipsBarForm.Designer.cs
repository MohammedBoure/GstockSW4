#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class PendingSlipsBarForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvMetroButton1 = null!;
    private Panel Panel1 = null!;
    private Panel RzFlowPanel1 = null!;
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
        this.ClientSize = new Size(536, 204);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(502, 10);
        AdvMetroButton1.Size = new Size(34, 30);
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        Panel1 = new Panel();
        Panel1.Name = "Panel1";
        Panel1.Location = new Point(0, 45);
        Panel1.Size = new Size(536, 159);
        Panel1.Dock = DockStyle.Fill;
        RzFlowPanel1 = new Panel();
        RzFlowPanel1.Name = "RzFlowPanel1";
        RzFlowPanel1.Location = new Point(0, 0);
        RzFlowPanel1.Size = new Size(536, 159);
        RzFlowPanel1.Dock = DockStyle.Fill;
        Panel1.Controls.Add(RzFlowPanel1);
        this.Controls.Add(Panel1);
        GradientLabel190 = new GradientLabel();
        GradientLabel190.Name = "GradientLabel190";
        GradientLabel190.Location = new Point(0, 0);
        GradientLabel190.Size = new Size(536, 10);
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
        GradientLabel5.Size = new Size(536, 35);
        GradientLabel5.Dock = DockStyle.Top;
        GradientLabel5.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel5.Text = "    Liste des bons en attente    ";
        GradientLabel5.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel5.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel5.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel5.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel5.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel5.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel5);
        this.Text = "Form56";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "PendingSlipsBarForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
