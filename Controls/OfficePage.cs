using System.ComponentModel;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Single page container hosted inside an OfficePager, matching Delphi TAdvOfficePage.
/// </summary>
public class OfficePage : Panel
{
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PageTitle { get; set; } = string.Empty;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string PageKey { get; set; } = string.Empty;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool TabVisible { get; set; } = true;
}
