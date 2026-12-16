#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class DeliveryNoteListForm
{
    private System.ComponentModel.IContainer? components = null;

    private StyledDataGridView DBGrid1 = null!;
    private GlowButton AdvGlowButton1 = null!;
    private GlowButton Image29 = null!;
    private GlowButton BitBtn27 = null!;
    private GlowButton btn2 = null!;
    private GradientLabel GradientLabel233 = null!;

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
        this.ClientSize = new Size(813, 402);
        DBGrid1 = new StyledDataGridView();
        DBGrid1.Name = "DBGrid1";
        DBGrid1.Location = new Point(2, 34);
        DBGrid1.Size = new Size(810, 310);
        DBGrid1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        DBGrid1.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid1.AddColumn("", "V", "bde", 64, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("idp", "Réf.", "ref", 100, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Raison", "raison", 292, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Nbr", "nbr", 80, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Montant", "mont", 150, DataGridViewContentAlignment.MiddleCenter);
        DBGrid1.AddColumn("", "Wilaya", "emailw", 120, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid1);
        AdvGlowButton1 = new GlowButton();
        AdvGlowButton1.Name = "AdvGlowButton1";
        AdvGlowButton1.Location = new Point(199, 350);
        AdvGlowButton1.Size = new Size(191, 50);
        AdvGlowButton1.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        AdvGlowButton1.Text = "Déslectionner Tout";
        AdvGlowButton1.ForeColor = Color.Black;
        AdvGlowButton1.GlyphLayout = ButtonGlyphLayout.Left;
        AdvGlowButton1.BackColorFrom = Color.FromArgb(190, 217, 238);
        AdvGlowButton1.BackColorTo = Color.FromArgb(160, 208, 238);
        AdvGlowButton1.HotColor = Color.FromArgb(45, 152, 218);
        AdvGlowButton1.DownColor = Color.FromArgb(69, 170, 242);
        AdvGlowButton1.BorderColor = Color.FromArgb(190, 217, 238);
        AdvGlowButton1.HotForeColor = Color.White;
        this.Controls.Add(AdvGlowButton1);
        Image29 = new GlowButton();
        Image29.Name = "Image29";
        Image29.Location = new Point(775, 0);
        Image29.Size = new Size(37, 34);
        Image29.Text = "";
        Image29.ForeColor = SystemColors.WindowText;
        Image29.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        Image29.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(Image29);
        BitBtn27 = new GlowButton();
        BitBtn27.Name = "BitBtn27";
        BitBtn27.Location = new Point(3, 350);
        BitBtn27.Size = new Size(191, 50);
        BitBtn27.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        BitBtn27.Text = "Sélectionner Tout";
        BitBtn27.ForeColor = Color.Black;
        BitBtn27.GlyphLayout = ButtonGlyphLayout.Left;
        BitBtn27.BackColorFrom = Color.FromArgb(190, 217, 238);
        BitBtn27.BackColorTo = Color.FromArgb(160, 208, 238);
        BitBtn27.HotColor = Color.FromArgb(45, 152, 218);
        BitBtn27.DownColor = Color.FromArgb(69, 170, 242);
        BitBtn27.BorderColor = Color.FromArgb(190, 217, 238);
        BitBtn27.HotForeColor = Color.White;
        this.Controls.Add(BitBtn27);
        btn2 = new GlowButton();
        btn2.Name = "btn2";
        btn2.Location = new Point(628, 350);
        btn2.Size = new Size(181, 50);
        btn2.Font = UiFontStore.GetFont("Arial", 9.8f, FontStyle.Bold);
        btn2.Text = "Document";
        btn2.ForeColor = Color.Black;
        btn2.NormalImage = UiImageStore.Get("img_82a491c776bf.png");
        btn2.HotImage = UiImageStore.Get("img_bcf7e76ab8c6.png");
        btn2.DownImage = UiImageStore.Get("img_bcf7e76ab8c6.png");
        btn2.GlyphLayout = ButtonGlyphLayout.Left;
        btn2.BackColorFrom = Color.FromArgb(190, 217, 238);
        btn2.BackColorTo = Color.FromArgb(160, 208, 238);
        btn2.HotColor = Color.FromArgb(45, 152, 218);
        btn2.DownColor = Color.FromArgb(69, 170, 242);
        btn2.BorderColor = Color.FromArgb(190, 217, 238);
        btn2.HotForeColor = Color.White;
        this.Controls.Add(btn2);
        GradientLabel233 = new GradientLabel();
        GradientLabel233.Name = "GradientLabel233";
        GradientLabel233.Location = new Point(-26, 0);
        GradientLabel233.Size = new Size(839, 35);
        GradientLabel233.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        GradientLabel233.Font = UiFontStore.GetFont("Arial", 14.2f, FontStyle.Bold);
        GradientLabel233.Text = "Bordereau d'envoi";
        GradientLabel233.ColorFrom = Color.FromArgb(21, 98, 163);
        GradientLabel233.ColorTo = Color.FromArgb(79, 144, 194);
        GradientLabel233.ForeColor = Color.White;
        GradientLabel233.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel233.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(GradientLabel233);
        this.Text = "Form59";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "DeliveryNoteListForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
