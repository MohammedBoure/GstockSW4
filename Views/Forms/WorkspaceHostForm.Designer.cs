#nullable enable
using System.Drawing;
using System.Windows.Forms;
using GStockSW4.Controls;

namespace GStockSW4.Views.Forms;

partial class WorkspaceHostForm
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
        this.BackColor = SystemColors.Control;
        this.ClientSize = new Size(1000, 700);
        this.Text = "Form45";
        this.FormBorderStyle = FormBorderStyle.None;
        this.Name = "WorkspaceHostForm";
        this.ResumeLayout(false);
        this.PerformLayout();
    }
}
