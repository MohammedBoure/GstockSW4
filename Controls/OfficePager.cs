using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace GStockSW4.Controls;

/// <summary>
/// Custom-drawn Office Ribbon / Tabbed Pager matching Delphi TAdvOfficePager + TAdvOfficePagerOfficeStyler.
/// </summary>
public class OfficePager : Control
{
    private readonly List<OfficePage> _pages = new();
    private readonly List<Rectangle> _tabRects = new();
    private int _selectedIndex = -1;
    private int _hoveredIndex = -1;

    public OfficePager()
    {
        SetStyle(
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.UserPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        TabFont = UiFontStore.GetFont("Century Gothic", 9.5f, FontStyle.Bold);
    }

    public event EventHandler? SelectedIndexChanged;

    public IReadOnlyList<OfficePage> Pages => _pages;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public bool ShowTabs { get; set; } = true;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int TabHeight { get; set; } = 30;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabBarBackColor { get; set; } = Color.FromArgb(79, 144, 194);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabBarBackColorTo { get; set; } = Color.FromArgb(85, 97, 163);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabNormalColor { get; set; } = Color.Transparent;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabSelectedColor { get; set; } = Color.White;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabHoverColor { get; set; } = Color.FromArgb(230, 240, 252);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabTextColor { get; set; } = Color.White;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabSelectedTextColor { get; set; } = Color.FromArgb(33, 86, 147);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color TabHoverTextColor { get; set; } = Color.Red;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color PageBorderColor { get; set; } = Color.FromArgb(204, 214, 224);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color PageBackColor { get; set; } = Color.FromArgb(245, 247, 250);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Font TabFont { get; set; }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SelectedIndex
    {
        get => _selectedIndex;
        set
        {
            if (value < 0 || value >= _pages.Count || _selectedIndex == value) return;
            _selectedIndex = value;
            UpdatePageVisibility();
            Invalidate();
            SelectedIndexChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public OfficePage? SelectedPage => _selectedIndex >= 0 && _selectedIndex < _pages.Count ? _pages[_selectedIndex] : null;

    public void AddPage(OfficePage page)
    {
        page.Visible = false;
        _pages.Add(page);
        Controls.Add(page);
        LayoutPages();
        if (_selectedIndex == -1)
        {
            SelectedIndex = 0;
        }
        else
        {
            UpdatePageVisibility();
        }
        Invalidate();
    }

    public bool SelectPage(string keyOrTitle)
    {
        for (int i = 0; i < _pages.Count; i++)
        {
            if (string.Equals(_pages[i].PageKey, keyOrTitle, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(_pages[i].Name, keyOrTitle, StringComparison.OrdinalIgnoreCase) ||
                string.Equals(_pages[i].PageTitle, keyOrTitle, StringComparison.OrdinalIgnoreCase))
            {
                SelectedIndex = i;
                return true;
            }
        }
        return false;
    }

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutPages();
    }

    private void LayoutPages()
    {
        int top = ShowTabs ? TabHeight : 0;
        int bottomPad = ShowTabs ? 1 : 0;
        var area = new Rectangle(0, top, Math.Max(1, Width), Math.Max(1, Height - top - bottomPad));
        foreach (var pg in _pages)
        {
            pg.Bounds = area;
        }
        ComputeTabRects();
        UpdatePageVisibility();
    }

    private void UpdatePageVisibility()
    {
        for (int i = 0; i < _pages.Count; i++)
        {
            bool active = (i == _selectedIndex);
            _pages[i].Visible = active;
            if (active)
            {
                _pages[i].BringToFront();
            }
        }
    }

    private void ComputeTabRects()
    {
        _tabRects.Clear();
        if (!ShowTabs) return;

        int x = 6;
        using var g = CreateGraphics();
        foreach (var pg in _pages)
        {
            if (!pg.TabVisible)
            {
                _tabRects.Add(Rectangle.Empty);
                continue;
            }

            var title = string.IsNullOrWhiteSpace(pg.PageTitle) ? pg.Name : pg.PageTitle;
            var measured = TextRenderer.MeasureText(g, title, TabFont);
            int w = Math.Max(70, measured.Width + 24);
            _tabRects.Add(new Rectangle(x, 3, w, Math.Max(18, TabHeight - 3)));
            x += w + 2;
        }
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        if (!ShowTabs) return;
        int hit = -1;
        for (int i = 0; i < _tabRects.Count; i++)
        {
            if (!_tabRects[i].IsEmpty && _pages[i].Enabled && _tabRects[i].Contains(e.Location))
            {
                hit = i;
                break;
            }
        }
        if (hit != _hoveredIndex)
        {
            _hoveredIndex = hit;
            Cursor = hit >= 0 ? Cursors.Hand : Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        if (_hoveredIndex != -1)
        {
            _hoveredIndex = -1;
            Cursor = Cursors.Default;
            Invalidate();
        }
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!ShowTabs || e.Button != MouseButtons.Left) return;
        for (int i = 0; i < _tabRects.Count; i++)
        {
            if (!_tabRects[i].IsEmpty && _pages[i].Enabled && _tabRects[i].Contains(e.Location))
            {
                SelectedIndex = i;
                break;
            }
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        var rect = ClientRectangle;
        if (rect.Width <= 0 || rect.Height <= 0) return;

        if (ShowTabs)
        {
            var barRect = new Rectangle(0, 0, rect.Width, TabHeight);
            var c1 = TabBarBackColor == Color.Transparent ? Color.FromArgb(79, 144, 194) : TabBarBackColor;
            var c2 = TabBarBackColorTo == Color.Transparent ? c1 : TabBarBackColorTo;
            using (var barBrush = new LinearGradientBrush(barRect, c1, c2, LinearGradientMode.Horizontal))
            {
                e.Graphics.FillRectangle(barBrush, barRect);
            }

            if (_tabRects.Count != _pages.Count)
                ComputeTabRects();

            for (int i = 0; i < _pages.Count; i++)
            {
                var tr = _tabRects[i];
                if (tr.IsEmpty) continue;

                bool isEnabled = _pages[i].Enabled;
                bool isSel = (i == _selectedIndex);
                bool isHot = isEnabled && (i == _hoveredIndex);

                Color fill = isSel ? TabSelectedColor : (isHot ? TabHoverColor : TabNormalColor);
                if (fill != Color.Transparent)
                {
                    using var tb = new SolidBrush(fill);
                    e.Graphics.FillRectangle(tb, tr);
                }

                if (isSel && PageBorderColor != Color.Transparent)
                {
                    using var p = new Pen(PageBorderColor, 1f);
                    e.Graphics.DrawLine(p, tr.Left, tr.Top, tr.Left, tr.Bottom);
                    e.Graphics.DrawLine(p, tr.Left, tr.Top, tr.Right, tr.Top);
                    e.Graphics.DrawLine(p, tr.Right, tr.Top, tr.Right, tr.Bottom);
                }

                Color tc = !isEnabled
                    ? Color.FromArgb(145, 185, 215)
                    : (isSel ? TabSelectedTextColor : (isHot ? TabHoverTextColor : TabTextColor));
                var title = (string.IsNullOrWhiteSpace(_pages[i].PageTitle) ? _pages[i].Name : _pages[i].PageTitle).Replace("&&", "&");
                TextRenderer.DrawText(e.Graphics, title, TabFont, tr, tc,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix);
            }
        }

        var bodyRect = new Rectangle(0, ShowTabs ? TabHeight : 0, rect.Width, Math.Max(1, rect.Height - (ShowTabs ? TabHeight : 0)));
        using (var bg = new SolidBrush(PageBackColor == Color.Transparent ? SystemColors.Control : PageBackColor))
        {
            e.Graphics.FillRectangle(bg, bodyRect);
        }

        if (ShowTabs && PageBorderColor != Color.Transparent)
        {
            using var sepPen = new Pen(PageBorderColor, 1f);
            e.Graphics.DrawLine(sepPen, 0, rect.Height - 1, rect.Width, rect.Height - 1);
        }
    }
}
