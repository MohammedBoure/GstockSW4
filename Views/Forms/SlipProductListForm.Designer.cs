#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class SlipProductListForm
{
    private System.ComponentModel.IContainer? components = null;

    private GlowButton AdvMetroButton2 = null!;
    private StyledDataGridView DBGrid4 = null!;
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
        this.ClientSize = new Size(626, 591);
        AdvMetroButton2 = new GlowButton();
        AdvMetroButton2.Name = "AdvMetroButton2";
        AdvMetroButton2.Location = new Point(595, 8);
        AdvMetroButton2.Size = new Size(31, 35);
        AdvMetroButton2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdvMetroButton2.Text = "";
        AdvMetroButton2.ForeColor = SystemColors.WindowText;
        AdvMetroButton2.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton2.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton2);
        DBGrid4 = new StyledDataGridView();
        DBGrid4.Name = "DBGrid4";
        DBGrid4.Location = new Point(0, 45);
        DBGrid4.Size = new Size(626, 546);
        DBGrid4.Dock = DockStyle.Fill;
        DBGrid4.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid4.AddColumn("idp", "No.", "nbr", 30, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Désignation", "nomp", 322, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Prix", "pv", 100, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Qté", "qv", 70, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Montant", "mont", 100, DataGridViewContentAlignment.MiddleRight);
        this.Controls.Add(DBGrid4);
        GradientLabel190 = new GradientLabel();
        GradientLabel190.Name = "GradientLabel190";
        GradientLabel190.Location = new Point(0, 0);
        GradientLabel190.Size = new Size(626, 10);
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
        GradientLabel5.Size = new Size(626, 35);
        GradientLabel5.Dock = DockStyle.Top;
        GradientLabel5.Font = UiFontStore.GetFont("Arial", 12.0f, FontStyle.Bold);
        GradientLabel5.Text = "    Liste de produits du bon    ";
        GradientLabel5.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel5.ColorTo = Color.FromArgb(21, 98, 163);
        GradientLabel5.ForeColor = Color.FromArgb(21, 98, 163);
        GradientLabel5.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel5.GradientStyle = GradientLabelStyle.CenterLine;
        GradientLabel5.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel5);
        this.Text = "Form60";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "SlipProductListForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
