#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Pages;

partial class PageRecup
{
    private System.ComponentModel.IContainer? components = null;

    private Panel Panel55 = null!;
    private Panel Panel58 = null!;
    private GradientLabel GradientLabel408 = null!;
    private Panel Panel57 = null!;
    private GradientLabel GradientLabel404 = null!;
    private Panel Panel56 = null!;
    private GradientLabel GradientLabel403 = null!;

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
        this.BackColor = Color.FromArgb(231, 239, 245);
        this.Size = new Size(1268, 570);
        Panel55 = new Panel();
        Panel55.Name = "Panel55";
        Panel55.Location = new Point(2, 2);
        Panel55.Size = new Size(1264, 566);
        Panel55.Dock = DockStyle.Fill;
        Panel58 = new Panel();
        Panel58.Name = "Panel58";
        Panel58.Location = new Point(784, 27);
        Panel58.Size = new Size(480, 539);
        Panel58.Dock = DockStyle.Right;
        GradientLabel408 = new GradientLabel();
        GradientLabel408.Name = "GradientLabel408";
        GradientLabel408.Location = new Point(1, 1);
        GradientLabel408.Size = new Size(480, 26);
        GradientLabel408.Font = UiFontStore.GetFont("Century Gothic", 9.8f, FontStyle.Bold);
        GradientLabel408.Text = "Infos";
        GradientLabel408.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel408.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel408.ForeColor = Color.White;
        GradientLabel408.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel408.GradientStyle = GradientLabelStyle.FullVertical;
        Panel58.Controls.Add(GradientLabel408);
        Panel55.Controls.Add(Panel58);
        Panel57 = new Panel();
        Panel57.Name = "Panel57";
        Panel57.Location = new Point(0, 27);
        Panel57.Size = new Size(480, 539);
        Panel57.Dock = DockStyle.Left;
        GradientLabel404 = new GradientLabel();
        GradientLabel404.Name = "GradientLabel404";
        GradientLabel404.Location = new Point(0, 1);
        GradientLabel404.Size = new Size(480, 26);
        GradientLabel404.Font = UiFontStore.GetFont("Century Gothic", 9.8f, FontStyle.Bold);
        GradientLabel404.Text = "Infos";
        GradientLabel404.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel404.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel404.ForeColor = Color.White;
        GradientLabel404.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel404.GradientStyle = GradientLabelStyle.FullVertical;
        Panel57.Controls.Add(GradientLabel404);
        Panel55.Controls.Add(Panel57);
        Panel56 = new Panel();
        Panel56.Name = "Panel56";
        Panel56.Location = new Point(0, 0);
        Panel56.Size = new Size(1264, 27);
        Panel56.Dock = DockStyle.Top;
        GradientLabel403 = new GradientLabel();
        GradientLabel403.Name = "GradientLabel403";
        GradientLabel403.Location = new Point(0, 0);
        GradientLabel403.Size = new Size(1262, 27);
        GradientLabel403.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel403.Font = UiFontStore.GetFont("Century Gothic", 12.0f, FontStyle.Bold);
        GradientLabel403.Text = "Recup";
        GradientLabel403.ColorFrom = Color.FromArgb(79, 144, 194);
        GradientLabel403.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel403.ForeColor = Color.White;
        GradientLabel403.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel403.GradientStyle = GradientLabelStyle.FullVertical;
        Panel56.Controls.Add(GradientLabel403);
        Panel55.Controls.Add(Panel56);
        this.Controls.Add(Panel55);
        this.Name = "PageRecup";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
