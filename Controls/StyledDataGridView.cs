using System.Drawing;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Styled DataGridView matching Delphi TMS TDBAdvGrid and VCL TDBGrid.
/// Ready for SQL Server DataTable / BindingSource binding via DataPropertyName.
/// </summary>
public class StyledDataGridView : DataGridView
{
    public StyledDataGridView()
    {
        EnableHeadersVisualStyles = false;
        RowHeadersVisible = false;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        ReadOnly = true;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        MultiSelect = false;
        BorderStyle = BorderStyle.FixedSingle;
        BackgroundColor = Color.White;
        GridColor = Color.FromArgb(224, 224, 224);
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        ColumnHeadersHeight = 35;
        RowTemplate.Height = 36;

        ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(223, 232, 232),
            ForeColor = Color.Black,
            Font = UiFontStore.GetFont("Tahoma", 9.5f, FontStyle.Bold),
            Alignment = DataGridViewContentAlignment.MiddleCenter,
            SelectionBackColor = Color.FromArgb(223, 232, 232),
            SelectionForeColor = Color.Black
        };

        DefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.White,
            ForeColor = Color.Black,
            Font = UiFontStore.GetFont("Calibri", 11f, FontStyle.Regular),
            SelectionBackColor = Color.FromArgb(210, 226, 248),
            SelectionForeColor = Color.Black,
            Alignment = DataGridViewContentAlignment.MiddleCenter
        };

        AlternatingRowsDefaultCellStyle = new DataGridViewCellStyle
        {
            BackColor = Color.FromArgb(245, 247, 250),
            ForeColor = Color.Black,
            SelectionBackColor = Color.FromArgb(210, 226, 248),
            SelectionForeColor = Color.Black
        };
    }

    /// <summary>
    /// Adds a typed column pre-bound to a SQL Server field name.
    /// </summary>
    public void AddColumn(
        string name,
        string header,
        string fieldName,
        int width,
        DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleCenter)
    {
        var col = new DataGridViewTextBoxColumn
        {
            Name = string.IsNullOrWhiteSpace(name) ? $"col_{Columns.Count}" : name,
            HeaderText = header,
            DataPropertyName = fieldName,
            Width = Math.Max(20, width),
            SortMode = DataGridViewColumnSortMode.Automatic,
            DefaultCellStyle = new DataGridViewCellStyle { Alignment = align }
        };
        Columns.Add(col);
    }
}
