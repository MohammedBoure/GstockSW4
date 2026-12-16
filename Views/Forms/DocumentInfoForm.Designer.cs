#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class DocumentInfoForm
{
    private System.ComponentModel.IContainer? components = null;

    private LookupTextBox AdvLUEdit103 = null!;
    private LookupTextBox AdvLUEdit102 = null!;
    private GlowButton AdvShapeButton60 = null!;
    private GlowButton AdvMetroButton1 = null!;
    private StyledDataGridView DBGrid15 = null!;
    private LookupTextBox Edit115 = null!;
    private GradientLabel GradientLabel571 = null!;
    private GradientLabel GradientLabel59 = null!;
    private GradientLabel gl1 = null!;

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
        this.ClientSize = new Size(772, 680);
        AdvLUEdit103 = new LookupTextBox();
        AdvLUEdit103.Name = "AdvLUEdit103";
        AdvLUEdit103.Location = new Point(489, 616);
        AdvLUEdit103.Size = new Size(200, 26);
        AdvLUEdit103.Anchor = AnchorStyles.Bottom;
        AdvLUEdit103.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvLUEdit103.Text = "";
        AdvLUEdit103.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit103.BackColor = SystemColors.Control;
        AdvLUEdit103.ForeColor = Color.Black;
        AdvLUEdit103.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit103);
        AdvLUEdit102 = new LookupTextBox();
        AdvLUEdit102.Name = "AdvLUEdit102";
        AdvLUEdit102.Location = new Point(50, 614);
        AdvLUEdit102.Size = new Size(200, 26);
        AdvLUEdit102.Anchor = AnchorStyles.Bottom;
        AdvLUEdit102.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        AdvLUEdit102.Text = "";
        AdvLUEdit102.BorderColor = Color.FromArgb(21, 98, 163);
        AdvLUEdit102.BackColor = SystemColors.Control;
        AdvLUEdit102.ForeColor = Color.Black;
        AdvLUEdit102.TextAlign = HorizontalAlignment.Center;
        this.Controls.Add(AdvLUEdit102);
        AdvShapeButton60 = new GlowButton();
        AdvShapeButton60.Name = "AdvShapeButton60";
        AdvShapeButton60.Location = new Point(7, 39);
        AdvShapeButton60.Size = new Size(22, 22);
        AdvShapeButton60.Font = UiFontStore.GetFont("Montserrat Alternates Medium", 14.2f, FontStyle.Bold);
        AdvShapeButton60.Text = "";
        AdvShapeButton60.ForeColor = Color.Gray;
        AdvShapeButton60.NormalImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton60.HotImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton60.DownImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton60.DisabledImage = UiImageStore.Get("img_e5d9cde473ed.png");
        AdvShapeButton60.GlyphLayout = ButtonGlyphLayout.Left;
        AdvShapeButton60.ImageOnlyMode = true;
        AdvShapeButton60.ShowBorder = false;
        this.Controls.Add(AdvShapeButton60);
        AdvMetroButton1 = new GlowButton();
        AdvMetroButton1.Name = "AdvMetroButton1";
        AdvMetroButton1.Location = new Point(696, 5);
        AdvMetroButton1.Size = new Size(24, 24);
        AdvMetroButton1.Text = "";
        AdvMetroButton1.ForeColor = SystemColors.WindowText;
        AdvMetroButton1.NormalImage = UiImageStore.Get("img_4db5b2bf06d9.png");
        AdvMetroButton1.GlyphLayout = ButtonGlyphLayout.Left;
        this.Controls.Add(AdvMetroButton1);
        DBGrid15 = new StyledDataGridView();
        DBGrid15.Name = "DBGrid15";
        DBGrid15.Location = new Point(0, 70);
        DBGrid15.Size = new Size(772, 531);
        DBGrid15.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        DBGrid15.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid15.AddColumn("idp", "No.", "nbr", 40, DataGridViewContentAlignment.MiddleCenter);
        DBGrid15.AddColumn("", "Désignation", "nompm", 408, DataGridViewContentAlignment.MiddleCenter);
        DBGrid15.AddColumn("", "Qté", "qm", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid15.AddColumn("", "Unité", "um", 60, DataGridViewContentAlignment.MiddleCenter);
        DBGrid15.AddColumn("", "Prix", "pm", 100, DataGridViewContentAlignment.MiddleCenter);
        DBGrid15.AddColumn("", "Montant", "montm", 100, DataGridViewContentAlignment.MiddleCenter);
        this.Controls.Add(DBGrid15);
        Edit115 = new LookupTextBox();
        Edit115.Name = "Edit115";
        Edit115.Location = new Point(0, 39);
        Edit115.Size = new Size(772, 27);
        Edit115.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        Edit115.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        Edit115.Text = "";
        Edit115.PlaceholderText = "          RECHERCHE";
        Edit115.BackColor = SystemColors.Control;
        Edit115.ForeColor = SystemColors.WindowText;
        Edit115.CharacterCasing = CharacterCasing.Upper;
        this.Controls.Add(Edit115);
        GradientLabel571 = new GradientLabel();
        GradientLabel571.Name = "GradientLabel571";
        GradientLabel571.Location = new Point(489, 646);
        GradientLabel571.Size = new Size(200, 26);
        GradientLabel571.Anchor = AnchorStyles.Bottom;
        GradientLabel571.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        GradientLabel571.Text = "Montant Total";
        GradientLabel571.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel571.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel571.ForeColor = Color.Black;
        GradientLabel571.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel571.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel571.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel571);
        GradientLabel59 = new GradientLabel();
        GradientLabel59.Name = "GradientLabel59";
        GradientLabel59.Location = new Point(54, 644);
        GradientLabel59.Size = new Size(200, 26);
        GradientLabel59.Anchor = AnchorStyles.Bottom;
        GradientLabel59.Font = UiFontStore.GetFont("Century Gothic", 9.0f, FontStyle.Bold);
        GradientLabel59.Text = "Nbr de Produits";
        GradientLabel59.ColorFrom = Color.FromArgb(96, 175, 207);
        GradientLabel59.ColorTo = Color.FromArgb(53, 144, 194);
        GradientLabel59.ForeColor = Color.Black;
        GradientLabel59.TextAlign = ContentAlignment.MiddleCenter;
        GradientLabel59.GradientStyle = GradientLabelStyle.BottomLine;
        GradientLabel59.IsTransparentBackground = true;
        this.Controls.Add(GradientLabel59);
        gl1 = new GradientLabel();
        gl1.Name = "gl1";
        gl1.Location = new Point(0, 0);
        gl1.Size = new Size(772, 35);
        gl1.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        gl1.Font = UiFontStore.GetFont("Century Gothic", 11.2f, FontStyle.Bold);
        gl1.Text = "Infos";
        gl1.ColorFrom = Color.FromArgb(79, 144, 194);
        gl1.ColorTo = Color.FromArgb(21, 98, 163);
        gl1.ForeColor = Color.White;
        gl1.TextAlign = ContentAlignment.MiddleCenter;
        gl1.GradientStyle = GradientLabelStyle.FullVertical;
        this.Controls.Add(gl1);
        this.Text = "Form29";
        this.FormBorderStyle = FormBorderStyle.None;
        this.StartPosition = FormStartPosition.CenterScreen;
        this.Name = "DocumentInfoForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
