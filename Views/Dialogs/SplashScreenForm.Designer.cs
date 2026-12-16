#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Dialogs;

partial class SplashScreenForm
{
    private System.ComponentModel.IContainer? components = null;

    private ProgressBar AdvSmoothProgressBar1 = null!;
    private PictureBox cxImage1 = null!;
    private ProgressBar ProgressBar1 = null!;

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
        this.ClientSize = new Size(795, 500);
        AdvSmoothProgressBar1 = new ProgressBar();
        AdvSmoothProgressBar1.Name = "AdvSmoothProgressBar1";
        AdvSmoothProgressBar1.Location = new Point(0, 400);
        AdvSmoothProgressBar1.Size = new Size(795, 33);
        this.Controls.Add(AdvSmoothProgressBar1);
        cxImage1 = new PictureBox();
        cxImage1.Name = "cxImage1";
        cxImage1.Location = new Point(-4, -4);
        cxImage1.Size = new Size(100, 24);
        cxImage1.SizeMode = PictureBoxSizeMode.Normal;
        cxImage1.BackColor = Color.Transparent;
        this.Controls.Add(cxImage1);
        ProgressBar1 = new ProgressBar();
        ProgressBar1.Name = "ProgressBar1";
        ProgressBar1.Location = new Point(4, 400);
        ProgressBar1.Size = new Size(788, 28);
        ProgressBar1.Visible = false;
        this.Controls.Add(ProgressBar1);
        this.Text = "splashscreen";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "SplashScreenForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
