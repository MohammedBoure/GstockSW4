#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Dialogs;

partial class ModalBackdropForm
{
    private System.ComponentModel.IContainer? components = null;

    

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
        this.BackColor = Color.Black;
        this.ClientSize = new Size(1247, 638);
        this.Text = "Form13";
        this.FormBorderStyle = FormBorderStyle.None;
        this.WindowState = FormWindowState.Maximized;
        this.Opacity = 0.71;
        this.Name = "ModalBackdropForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
