#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class BannerPopupForm
{
    private System.ComponentModel.IContainer? components = null;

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
        Image1 = new PictureBox();
        Image1.Name = "Image1";
        Image1.Location = new Point(0, 0);
        Image1.Size = new Size(729, 240);
        Image1.Image = UiImageStore.Get("img_eb5d32e271ea.bmp");
        Image1.SizeMode = PictureBoxSizeMode.CenterImage;
        Image1.BackColor = Color.Transparent;
        this.Controls.Add(Image1);
        this.AutoScaleMode = AutoScaleMode.None;
        this.BackColor = SystemColors.Control;
        this.ClientSize = new Size(730, 240);
        this.Text = "Form52";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "BannerPopupForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
