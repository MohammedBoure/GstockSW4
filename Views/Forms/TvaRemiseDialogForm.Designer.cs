#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class TvaRemiseDialogForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton BitBtn27 = null!;
    private GroupBox sGroupBox1 = null!;
    private LookupTextBox etva = null!;
    private LookupTextBox eremise = null!;
    private GradientLabel GradientLabel4 = null!;
    private GradientLabel GradientLabel1 = null!;
    private GradientLabel GradientLabel2 = null!;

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
        this.ClientSize = new Size(225, 215);
        BitBtn27 = new GlowButton();
        BitBtn27.Name = "BitBtn27";
        BitBtn27.Location = new Point(0, 159);
        BitBtn27.Size = new Size(225, 55);
        BitBtn27.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        BitBtn27.Text = "OK";
        BitBtn27.ForeColor = SystemColors.WindowText;
        BitBtn27.NormalImage = UiImageStore.Get("img_70bf7b1d7224.png");
        BitBtn27.GlyphLayout = ButtonGlyphLayout.Left;
        BitBtn27.BackColorFrom = Color.FromArgb(190, 217, 238);
        BitBtn27.BackColorTo = Color.FromArgb(160, 208, 238);
        BitBtn27.HotColor = Color.FromArgb(45, 152, 218);
        BitBtn27.DownColor = Color.FromArgb(69, 170, 242);
        BitBtn27.BorderColor = Color.FromArgb(190, 217, 238);
        BitBtn27.HotForeColor = Color.White;
        this.Controls.Add(BitBtn27);
        sGroupBox1 = new GroupBox();
        sGroupBox1.Name = "sGroupBox1";
        sGroupBox1.Location = new Point(0, 31);
        sGroupBox1.Size = new Size(225, 128);
        sGroupBox1.Text = "";
        etva = new LookupTextBox();
        etva.Name = "etva";
        etva.Location = new Point(116, 26);
        etva.Size = new Size(81, 30);
        etva.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        etva.Text = "0";
        etva.BorderColor = Color.FromArgb(21, 98, 163);
        etva.BackColor = SystemColors.Control;
        etva.ForeColor = SystemColors.WindowText;
        etva.TextAlign = HorizontalAlignment.Center;
        sGroupBox1.Controls.Add(etva);
        eremise = new LookupTextBox();
        eremise.Name = "eremise";
        eremise.Location = new Point(116, 77);
        eremise.Size = new Size(81, 30);
        eremise.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        eremise.Text = "0";
        eremise.BorderColor = Color.FromArgb(21, 98, 163);
        eremise.BackColor = SystemColors.Control;
        eremise.ForeColor = SystemColors.WindowText;
        eremise.TextAlign = HorizontalAlignment.Center;
        sGroupBox1.Controls.Add(eremise);
        GradientLabel4 = new GradientLabel();
        GradientLabel4.Name = "GradientLabel4";
        GradientLabel4.Location = new Point(11, 77);
        GradientLabel4.Size = new Size(100, 30);
        GradientLabel4.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        GradientLabel4.Text = "Remise";
        GradientLabel4.ColorFrom = Color.FromArgb(190, 217, 238);
        GradientLabel4.ColorTo = Color.FromArgb(160, 208, 238);
        GradientLabel4.ForeColor = SystemColors.WindowText;
        GradientLabel4.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel4.GradientStyle = GradientLabelStyle.FullVertical;
        sGroupBox1.Controls.Add(GradientLabel4);
        GradientLabel1 = new GradientLabel();
        GradientLabel1.Name = "GradientLabel1";
        GradientLabel1.Location = new Point(11, 26);
        GradientLabel1.Size = new Size(100, 30);
        GradientLabel1.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        GradientLabel1.Text = "TVA";
        GradientLabel1.ColorFrom = Color.FromArgb(190, 217, 238);
        GradientLabel1.ColorTo = Color.FromArgb(160, 208, 238);
        GradientLabel1.ForeColor = SystemColors.WindowText;
        GradientLabel1.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel1.GradientStyle = GradientLabelStyle.FullVertical;
        sGroupBox1.Controls.Add(GradientLabel1);
        this.Controls.Add(sGroupBox1);
        GradientLabel2 = new GradientLabel();
        GradientLabel2.Name = "GradientLabel2";
        GradientLabel2.Location = new Point(0, 0);
        GradientLabel2.Size = new Size(225, 30);
        GradientLabel2.Font = UiFontStore.GetFont("Century Gothic", 9.8f, FontStyle.Bold);
        GradientLabel2.Text = "TVA && Remise";
        GradientLabel2.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel2.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel2.ForeColor = Color.White;
        GradientLabel2.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel2.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel2);
        this.Text = "TvaRemiseDialogForm";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "TvaRemiseDialogForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
