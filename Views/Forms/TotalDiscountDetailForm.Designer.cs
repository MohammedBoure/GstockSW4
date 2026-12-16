#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class TotalDiscountDetailForm
{
    private System.ComponentModel.IContainer? components = null;

    private GradientLabel GradientLabel591 = null!;
    private Panel Panel111 = null!;
    private PictureBox Image44 = null!;
    private Label Label21 = null!;
    private LookupTextBox AdvLUEdit48 = null!;
    private Panel Panel1 = null!;
    private PictureBox Image1 = null!;
    private Label Label1 = null!;
    private LookupTextBox AdvLUEdit1 = null!;
    private Panel Panel2 = null!;
    private PictureBox Image2 = null!;
    private Label Label2 = null!;
    private LookupTextBox AdvLUEdit2 = null!;
    private GlowButton AdvShapeButton4 = null!;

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
        GradientLabel591 = new GradientLabel();
        GradientLabel591.Name = "GradientLabel591";
        GradientLabel591.Location = new Point(0, 0);
        GradientLabel591.Size = new Size(424, 35);
        GradientLabel591.Dock = DockStyle.Top;
        GradientLabel591.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel591.Text = "    Détail du Remise Total    ";
        GradientLabel591.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel591.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel591.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel591.TextAlign = ContentAlignment.MiddleCenter;
        this.Controls.Add(GradientLabel591);
        Panel111 = new Panel();
        Panel111.Name = "Panel111";
        Panel111.Location = new Point(55, 56);
        Panel111.Size = new Size(318, 73);
        Image44 = new PictureBox();
        Image44.Name = "Image44";
        Image44.Location = new Point(0, 2);
        Image44.Size = new Size(100, 70);
        Image44.Image = UiImageStore.Get("img_e5c04af8d7c3.png");
        Image44.SizeMode = PictureBoxSizeMode.Zoom;
        Image44.BackColor = Color.Transparent;
        Panel111.Controls.Add(Image44);
        Label21 = new Label();
        Label21.Name = "Label21";
        Label21.Location = new Point(105, 10);
        Label21.Size = new Size(200, 19);
        Label21.Font = UiFontStore.GetFont("Arial", 11.2f, FontStyle.Bold);
        Label21.Text = "Vente";
        Label21.AutoSize = false;
        Label21.ForeColor = SystemColors.WindowText;
        Label21.BackColor = Color.Transparent;
        Label21.TextAlign = ContentAlignment.TopCenter;
        Panel111.Controls.Add(Label21);
        AdvLUEdit48 = new LookupTextBox();
        AdvLUEdit48.Name = "AdvLUEdit48";
        AdvLUEdit48.Location = new Point(105, 40);
        AdvLUEdit48.Size = new Size(200, 24);
        AdvLUEdit48.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        AdvLUEdit48.Text = "0.00";
        AdvLUEdit48.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit48.BackColor = SystemColors.Control;
        AdvLUEdit48.ForeColor = SystemColors.WindowText;
        AdvLUEdit48.ReadOnly = true;
        AdvLUEdit48.TextAlign = HorizontalAlignment.Center;
        Panel111.Controls.Add(AdvLUEdit48);
        this.Controls.Add(Panel111);
        Panel1 = new Panel();
        Panel1.Name = "Panel1";
        Panel1.Location = new Point(55, 160);
        Panel1.Size = new Size(318, 73);
        Image1 = new PictureBox();
        Image1.Name = "Image1";
        Image1.Location = new Point(0, 2);
        Image1.Size = new Size(100, 70);
        Image1.Image = UiImageStore.Get("img_86635153b738.png");
        Image1.SizeMode = PictureBoxSizeMode.Zoom;
        Image1.BackColor = Color.Transparent;
        Panel1.Controls.Add(Image1);
        Label1 = new Label();
        Label1.Name = "Label1";
        Label1.Location = new Point(106, 15);
        Label1.Size = new Size(200, 19);
        Label1.Font = UiFontStore.GetFont("Arial", 11.2f, FontStyle.Bold);
        Label1.Text = "Comptoir";
        Label1.AutoSize = false;
        Label1.ForeColor = SystemColors.WindowText;
        Label1.BackColor = Color.Transparent;
        Label1.TextAlign = ContentAlignment.TopCenter;
        Panel1.Controls.Add(Label1);
        AdvLUEdit1 = new LookupTextBox();
        AdvLUEdit1.Name = "AdvLUEdit1";
        AdvLUEdit1.Location = new Point(105, 40);
        AdvLUEdit1.Size = new Size(200, 24);
        AdvLUEdit1.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        AdvLUEdit1.Text = "0.00";
        AdvLUEdit1.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit1.BackColor = SystemColors.Control;
        AdvLUEdit1.ForeColor = SystemColors.WindowText;
        AdvLUEdit1.ReadOnly = true;
        AdvLUEdit1.TextAlign = HorizontalAlignment.Center;
        Panel1.Controls.Add(AdvLUEdit1);
        this.Controls.Add(Panel1);
        Panel2 = new Panel();
        Panel2.Name = "Panel2";
        Panel2.Location = new Point(55, 264);
        Panel2.Size = new Size(318, 73);
        Image2 = new PictureBox();
        Image2.Name = "Image2";
        Image2.Location = new Point(0, 2);
        Image2.Size = new Size(100, 70);
        Image2.Image = UiImageStore.Get("img_fb7bad1c86cd.png");
        Image2.SizeMode = PictureBoxSizeMode.Zoom;
        Image2.BackColor = Color.Transparent;
        Panel2.Controls.Add(Image2);
        Label2 = new Label();
        Label2.Name = "Label2";
        Label2.Location = new Point(105, 10);
        Label2.Size = new Size(200, 19);
        Label2.Font = UiFontStore.GetFont("Arial", 11.2f, FontStyle.Bold);
        Label2.Text = "Camion";
        Label2.AutoSize = false;
        Label2.ForeColor = SystemColors.WindowText;
        Label2.BackColor = Color.Transparent;
        Label2.TextAlign = ContentAlignment.TopCenter;
        Panel2.Controls.Add(Label2);
        AdvLUEdit2 = new LookupTextBox();
        AdvLUEdit2.Name = "AdvLUEdit2";
        AdvLUEdit2.Location = new Point(105, 40);
        AdvLUEdit2.Size = new Size(200, 24);
        AdvLUEdit2.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        AdvLUEdit2.Text = "0.00";
        AdvLUEdit2.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit2.BackColor = SystemColors.Control;
        AdvLUEdit2.ForeColor = SystemColors.WindowText;
        AdvLUEdit2.ReadOnly = true;
        AdvLUEdit2.TextAlign = HorizontalAlignment.Center;
        Panel2.Controls.Add(AdvLUEdit2);
        this.Controls.Add(Panel2);
        AdvShapeButton4 = new GlowButton();
        AdvShapeButton4.Name = "AdvShapeButton4";
        AdvShapeButton4.Location = new Point(0, 371);
        AdvShapeButton4.Size = new Size(424, 50);
        AdvShapeButton4.Dock = DockStyle.Bottom;
        AdvShapeButton4.Font = UiFontStore.GetFont("Arial", 9.0f, FontStyle.Bold);
        AdvShapeButton4.Text = "Quitter";
        AdvShapeButton4.ForeColor = Color.White;
        AdvShapeButton4.NormalImage = UiImageStore.Get("img_d136cb3635d4.png");
        AdvShapeButton4.HotImage = UiImageStore.Get("img_d136cb3635d4.png");
        AdvShapeButton4.DownImage = UiImageStore.Get("img_d136cb3635d4.png");
        AdvShapeButton4.BackColorFrom = Color.FromArgb(250, 82, 82);
        AdvShapeButton4.BackColorTo = Color.FromArgb(179, 57, 57);
        AdvShapeButton4.HotColor = Color.FromArgb(45, 152, 218);
        AdvShapeButton4.DownColor = Color.FromArgb(69, 170, 242);
        AdvShapeButton4.BorderColor = Color.FromArgb(250, 82, 82);
        AdvShapeButton4.HotForeColor = Color.White;
        this.Controls.Add(AdvShapeButton4);
        this.AutoScaleMode = AutoScaleMode.None;
        this.BackColor = SystemColors.Control;
        this.ClientSize = new Size(424, 421);
        this.Text = "Détail du Remise Total";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "TotalDiscountDetailForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
