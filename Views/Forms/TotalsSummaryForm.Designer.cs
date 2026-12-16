#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class TotalsSummaryForm
{
    private System.ComponentModel.IContainer? components = null;

    private StyledDataGridView DBGrid4 = null!;
    private Panel Panel3 = null!;
    private Label Label3 = null!;
    private Label Label2 = null!;
    private Label Label1 = null!;
    private GradientLabel desilab = null!;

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
        this.ClientSize = new Size(1008, 681);
        DBGrid4 = new StyledDataGridView();
        DBGrid4.Name = "DBGrid4";
        DBGrid4.Location = new Point(0, 179);
        DBGrid4.Size = new Size(1009, 502);
        DBGrid4.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right | AnchorStyles.Bottom;
        DBGrid4.Font = UiFontStore.GetFont("Calibri", 12.0f, FontStyle.Regular);
        DBGrid4.AddColumn("idp", "No.", "nbr", 30, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Code", "barcod", 150, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Designation", "nomp", 585, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "PV", "pv", 70, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Unite", "qv", 70, DataGridViewContentAlignment.MiddleCenter);
        DBGrid4.AddColumn("", "Montant", "mont", 100, DataGridViewContentAlignment.MiddleRight);
        this.Controls.Add(DBGrid4);
        Panel3 = new Panel();
        Panel3.Name = "Panel3";
        Panel3.Location = new Point(0, 0);
        Panel3.Size = new Size(1009, 180);
        Panel3.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        Panel3.BackColor = Color.FromArgb(23, 43, 82);
        Label3 = new Label();
        Label3.Name = "Label3";
        Label3.Location = new Point(912, 6);
        Label3.Size = new Size(45, 25);
        Label3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Label3.Font = UiFontStore.GetFont("Century Gothic", 15.8f, FontStyle.Bold);
        Label3.Text = "-----";
        Label3.AutoSize = true;
        Label3.ForeColor = Color.Yellow;
        Label3.BackColor = Color.Transparent;
        Label3.TextAlign = ContentAlignment.TopCenter;
        Panel3.Controls.Add(Label3);
        Label2 = new Label();
        Label2.Name = "Label2";
        Label2.Location = new Point(784, 6);
        Label2.Size = new Size(36, 25);
        Label2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        Label2.Font = UiFontStore.GetFont("Century Gothic", 15.8f, FontStyle.Bold);
        Label2.Text = "----";
        Label2.AutoSize = true;
        Label2.ForeColor = Color.Yellow;
        Label2.BackColor = Color.Transparent;
        Label2.TextAlign = ContentAlignment.TopCenter;
        Panel3.Controls.Add(Label2);
        Label1 = new Label();
        Label1.Name = "Label1";
        Label1.Location = new Point(20, 6);
        Label1.Size = new Size(59, 25);
        Label1.Font = UiFontStore.GetFont("Century Gothic", 15.8f, FontStyle.Bold);
        Label1.Text = "Total :";
        Label1.AutoSize = true;
        Label1.ForeColor = Color.Yellow;
        Label1.BackColor = Color.Transparent;
        Label1.TextAlign = ContentAlignment.TopCenter;
        Panel3.Controls.Add(Label1);
        desilab = new GradientLabel();
        desilab.Name = "desilab";
        desilab.Location = new Point(4, 6);
        desilab.Size = new Size(1006, 133);
        desilab.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        desilab.Font = UiFontStore.GetFont("Century Gothic", 39.8f, FontStyle.Bold);
        desilab.Text = "------";
        desilab.ColorFrom = Color.White;
        desilab.ColorTo = Color.White;
        desilab.ForeColor = Color.Yellow;
        desilab.TextAlign = ContentAlignment.MiddleCenter;
        desilab.GradientStyle = GradientLabelStyle.BottomLine;
        desilab.IsTransparentBackground = true;
        Panel3.Controls.Add(desilab);
        this.Controls.Add(Panel3);
        this.Text = "TotalsSummaryForm";
        this.StartPosition = FormStartPosition.CenterScreen;
        this.WindowState = FormWindowState.Maximized;
        this.Name = "TotalsSummaryForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
