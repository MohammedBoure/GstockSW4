#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class DatabaseCompactProgressForm
{
    private System.ComponentModel.IContainer? components = null;

    private ProgressBar ProgressBar1 = null!;
    private GradientLabel GradientLabel225 = null!;
    private PictureBox Image2 = null!;
    private PictureBox Image1 = null!;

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
        this.ClientSize = new Size(450, 184);
        ProgressBar1 = new ProgressBar();
        ProgressBar1.Name = "ProgressBar1";
        ProgressBar1.Location = new Point(0, 134);
        ProgressBar1.Size = new Size(449, 28);
        this.Controls.Add(ProgressBar1);
        GradientLabel225 = new GradientLabel();
        GradientLabel225.Name = "GradientLabel225";
        GradientLabel225.Location = new Point(1, 78);
        GradientLabel225.Size = new Size(449, 24);
        GradientLabel225.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel225.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        GradientLabel225.Text = "    Compact de la base de données en cours ...    ";
        GradientLabel225.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel225.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel225.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel225.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel225.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel225.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel225);
        Image2 = new PictureBox();
        Image2.Name = "Image2";
        Image2.Location = new Point(176, 8);
        Image2.Size = new Size(105, 64);
        Image2.Visible = false;
        Image2.Image = UiImageStore.Get("img_2746e8f4dd1f.png");
        Image2.SizeMode = PictureBoxSizeMode.Zoom;
        Image2.BackColor = Color.Transparent;
        this.Controls.Add(Image2);
        Image1 = new PictureBox();
        Image1.Name = "Image1";
        Image1.Location = new Point(176, 8);
        Image1.Size = new Size(105, 64);
        Image1.Image = UiImageStore.Get("img_4d4e14446075.png");
        Image1.SizeMode = PictureBoxSizeMode.Zoom;
        Image1.BackColor = Color.Transparent;
        this.Controls.Add(Image1);
        this.Text = "Form58";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Opacity = 0.78;
        this.Name = "DatabaseCompactProgressForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
