using System.Drawing.Drawing2D;
using System.Runtime.InteropServices;

namespace Burnout3.PlaylistStudio.App;

internal static class PanelPalette
{
    internal static readonly Color Canvas = Color.FromArgb(13, 15, 16), Ink = Color.FromArgb(248, 248, 247), Muted = Color.FromArgb(179, 180, 181), Line = Color.FromArgb(113, 115, 116), Orange = Color.FromArgb(255, 105, 0), Green = Color.FromArgb(119, 241, 65), Red = Color.FromArgb(244, 66, 61);
    internal static float Scale(Control c) => c.DeviceDpi / 96f;
    internal static GraphicsPath Round(RectangleF bounds, float radius)
    {
        var path = new GraphicsPath(); float d = radius * 2;
        path.AddArc(bounds.Left, bounds.Top, d, d, 180, 90); path.AddArc(bounds.Right - d, bounds.Top, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90); path.AddArc(bounds.Left, bounds.Bottom - d, d, d, 90, 90); path.CloseFigure(); return path;
    }
}

internal sealed class PanelActionButton : Button
{
    internal string Glyph = "";
    internal bool Primary;
    internal bool Destructive;
    internal bool Minimal;
    private bool hovered;
    internal PanelActionButton()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand; Margin = Padding.Empty;
        BackColor = PanelPalette.Canvas; ForeColor = PanelPalette.Ink;
    }
    protected override void OnMouseEnter(EventArgs e) { hovered = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { hovered = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; float s = PanelPalette.Scale(this);
        g.Clear(PanelPalette.Canvas);
        var rect = new RectangleF(s, s, Width - 2 * s, Height - 2 * s);
        using var shape = PanelPalette.Round(rect, 5 * s);
        Color fill = Primary ? (Enabled ? PanelPalette.Orange : Color.FromArgb(104, 63, 33)) : hovered && Enabled ? Color.FromArgb(34, 35, 36) : PanelPalette.Canvas;
        using var brush = new SolidBrush(fill); g.FillPath(brush, shape);
        if (Text.Contains("LB") || Text.Contains("RB"))
        {
            bool left = Text.Contains("LB"); float badgeX = (left ? 47 : 15)*s, badgeY = (Height-31*s)/2;
            using var pill = PanelPalette.Round(new RectangleF(badgeX, badgeY, 46*s, 31*s), 6*s);
            using var white = new Pen(Enabled ? PanelPalette.Ink : PanelPalette.Muted, 2*s); g.DrawPath(white, pill);
            using var badgeFont = new Font("Arial", 17, FontStyle.Bold | FontStyle.Italic);
            TextRenderer.DrawText(g, left ? "LB" : "RB", badgeFont, new Rectangle((int)badgeX, (int)badgeY, (int)(46*s), (int)(31*s)), Enabled ? PanelPalette.Ink : PanelPalette.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            float arrowX = (left ? 17 : 94)*s, arrowY = Height/2f;
            g.DrawLines(white, new PointF[] {new(arrowX+(left?9:0)*s,arrowY-12*s),new(arrowX+(left?0:9)*s,arrowY),new(arrowX+(left?9:0)*s,arrowY+12*s)});
            using var divider = new Pen(PanelPalette.Line, 1.2f*s);
            float dividerX = left ? Width-3*s : 3*s; g.DrawLine(divider, dividerX, 12*s, dividerX, Height-12*s);
            if(Focused) { using var focus = new Pen(PanelPalette.Orange, s); g.DrawPath(focus,pill); }
            return;
        }
        if (!Minimal && !Primary || Focused)
        {
            using var border = new Pen(Focused ? (Primary ? Color.White : PanelPalette.Orange) : PanelPalette.Line, (Focused ? 2.5f : 1.3f) * s); g.DrawPath(border, shape);
        }
        Color ink = !Enabled ? Color.FromArgb(131, 132, 133) : Primary ? Color.Black : PanelPalette.Ink;
        using var font = new Font(Primary ? "Arial Black" : "Arial", Primary ? 27 : Text == "×" ? 34 : 17, FontStyle.Bold | (Primary ? FontStyle.Italic : FontStyle.Regular));
        var textSize = TextRenderer.MeasureText(Text, font, Size.Empty, TextFormatFlags.NoPadding);
        float iconWidth = Glyph.Length > 0 ? (Primary ? 47 : 28) * s : 0;
        float gap = Glyph.Length > 0 ? 9 * s : 0;
        float x = Math.Max(7 * s, (Width - textSize.Width - iconWidth - gap) / 2);
        if (Glyph.Length > 0)
        {
            var iconRect = new RectangleF(x, (Height - iconWidth) / 2, iconWidth, iconWidth);
            DrawGlyph(g, iconRect, Glyph, Destructive && Enabled ? PanelPalette.Red : ink, Primary);
            x += iconWidth + gap;
        }
        var textRect = new Rectangle((int)x, 0, Math.Max(0, Width - (int)x - (int)(7 * s)), Height);
        TextRenderer.DrawText(g, Text, font, textRect, ink, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        if (Focused) { using var focus = new Pen(Primary ? Color.White : PanelPalette.Orange, s) { DashStyle = DashStyle.Dot }; g.DrawRectangle(focus, 5 * s, 5 * s, Width - 10 * s, Height - 10 * s); }
    }
    private static void DrawGlyph(Graphics g, RectangleF r, string glyph, Color color, bool primary)
    {
        float unit = r.Width / 32;
        using var pen = new Pen(color, 2.5f * unit) { StartCap = LineCap.Round, EndCap = LineCap.Round, LineJoin = LineJoin.Round };
        float X(float value) => r.Left + value * unit; float Y(float value) => r.Top + value * unit;
        if (primary)
        {
            using var fill = new SolidBrush(Color.Black); g.FillEllipse(fill, r);
            using var font = new Font("Arial", 24, FontStyle.Bold);
            TextRenderer.DrawText(g, "X", font, Rectangle.Round(r), PanelPalette.Orange, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding); return;
        }
        if (glyph == "B")
        {
            using var ring = new Pen(PanelPalette.Red, 2.5f * unit); g.DrawEllipse(ring, r);
            using var font = new Font("Arial", 19, FontStyle.Bold);
            TextRenderer.DrawText(g, "B", font, Rectangle.Round(r), PanelPalette.Red, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding); return;
        }
        switch (glyph)
        {
            case "+": g.DrawLine(pen, X(16), Y(4), X(16), Y(28)); g.DrawLine(pen, X(4), Y(16), X(28), Y(16)); break;
            case "import": g.DrawLine(pen, X(16), Y(2), X(16), Y(20)); g.DrawLines(pen, [new PointF(X(9), Y(13)), new PointF(X(16), Y(20)), new PointF(X(23), Y(13))]); g.DrawLines(pen, [new PointF(X(3), Y(19)), new PointF(X(3), Y(29)), new PointF(X(29), Y(29)), new PointF(X(29), Y(19))]); break;
            case "refresh": g.DrawArc(pen, X(3), Y(3), 25 * unit, 25 * unit, 205, 135); g.DrawArc(pen, X(3), Y(3), 25 * unit, 25 * unit, 25, 135); g.DrawLines(pen, [new PointF(X(25), Y(2)), new PointF(X(28), Y(10)), new PointF(X(20), Y(10))]); g.DrawLines(pen, [new PointF(X(7), Y(30)), new PointF(X(4), Y(22)), new PointF(X(12), Y(22))]); break;
            case "delete": g.DrawRectangle(pen, X(7), Y(8), 18 * unit, 22 * unit); g.DrawLine(pen, X(3), Y(7), X(29), Y(7)); g.DrawRectangle(pen, X(12), Y(2), 8 * unit, 5 * unit); g.DrawLine(pen, X(13), Y(12), X(13), Y(25)); g.DrawLine(pen, X(19), Y(12), X(19), Y(25)); break;
            default:
                using (var font = new Font("Arial", glyph is "LB" or "RB" ? 15 : 23, FontStyle.Bold))
                    TextRenderer.DrawText(g, glyph, font, Rectangle.Round(r), color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
                break;
        }
    }
}

internal sealed class PanelHeader : Control
{
    internal PanelHeader() { DoubleBuffered = true; BackColor = PanelPalette.Canvas; }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias; float s = PanelPalette.Scale(this);
        using var orange = new SolidBrush(PanelPalette.Orange);
        for (int i = 0; i < 3; i++) { float x = (6 + i * 19) * s; float y = (28 - i * 7) * s; g.FillPolygon(orange, [new PointF(x, 47 * s), new PointF(x + 13 * s, 47 * s), new PointF(x + 22 * s, y), new PointF(x + 8 * s, y)]); }
        using var font = new Font("Arial Black", 30, FontStyle.Italic);
        TextRenderer.DrawText(g, "PLAYLIST STUDIO", font, new Rectangle((int)(79 * s), 0, Math.Max(0, Width - (int)(80 * s)), (int)(58 * s)), PanelPalette.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        float line = Height - 5 * s; g.FillPolygon(orange, [new PointF(0, line), new PointF(Width - 61 * s, line), new PointF(Width - 66 * s, line + 5 * s), new PointF(0, line + 5 * s)]);
        for (int i = 0; i < 3; i++) { float x = Width - (56 - i * 18) * s; g.FillPolygon(orange, [new PointF(x, line), new PointF(x + 12 * s, line), new PointF(x + 7 * s, line + 5 * s), new PointF(x - 5 * s, line + 5 * s)]); }
    }
}

internal sealed class PanelPlaylistCombo : Button
{
    internal string PlaylistTitle = "Nenhuma playlist";
    internal string TrackCount = "Crie uma playlist para começar";
    private int selectedIndex = -1;
    private readonly ContextMenuStrip popup = new() { ShowImageMargin = false, BackColor = PanelPalette.Canvas, ForeColor = PanelPalette.Ink, Renderer = new PlaylistMenuRenderer() };
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal List<object> Items { get; } = [];
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal int SelectedIndex
    {
        get => selectedIndex;
        set { if (value < -1 || value >= Items.Count) throw new ArgumentOutOfRangeException(nameof(value)); if (selectedIndex == value) return; selectedIndex = value; Invalidate(); SelectedIndexChanged?.Invoke(this, EventArgs.Empty); }
    }
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal object? SelectedItem => selectedIndex >= 0 && selectedIndex < Items.Count ? Items[selectedIndex] : null;
    [System.ComponentModel.DesignerSerializationVisibility(System.ComponentModel.DesignerSerializationVisibility.Hidden)]
    internal bool DroppedDown { get => popup.Visible; set { if (value) ShowPopup(); else popup.Close(); } }
    internal event EventHandler? SelectedIndexChanged;
    internal PanelPlaylistCombo()
    {
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        FlatStyle = FlatStyle.Flat; FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand; AccessibleRole = AccessibleRole.ComboBox;
        BackColor = PanelPalette.Canvas; ForeColor = PanelPalette.Ink;
    }
    protected override void OnClick(EventArgs e) { base.OnClick(e); ShowPopup(); }
    private void ShowPopup()
    {
        if (!Enabled || Items.Count == 0 || popup.Visible) return;
        popup.Items.Clear(); popup.Font = Font;
        popup.MinimumSize = new Size(Width, 0);
        foreach (object entry in Items)
        {
            var item = new ToolStripMenuItem(entry.ToString()) { Checked = ReferenceEquals(entry, SelectedItem), ForeColor = PanelPalette.Ink, BackColor = PanelPalette.Canvas, Padding = new Padding(10, 7, 10, 7) };
            item.Click += (_, _) => { int index = Items.IndexOf(entry); if (index >= 0) SelectedIndex = index; };
            popup.Items.Add(item);
        }
        popup.Show(this, new Point(0, Height));
    }
    protected override bool IsInputKey(Keys keyData) => (keyData & Keys.KeyCode) is Keys.Up or Keys.Down or Keys.Left or Keys.Right or Keys.Home or Keys.End || base.IsInputKey(keyData);
    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData is Keys.Enter or Keys.Space or Keys.F4 || keyData == (Keys.Alt | Keys.Down))
        {
            ShowPopup(); return true;
        }
        return base.ProcessCmdKey(ref msg, keyData);
    }
    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (!DroppedDown && Items.Count > 0)
        {
            if (e.KeyCode is Keys.Up or Keys.Left) { SelectedIndex = PanelController.MoveIndex(SelectedIndex, Items.Count, -1); e.SuppressKeyPress = true; }
            else if (e.KeyCode is Keys.Down or Keys.Right) { SelectedIndex = PanelController.MoveIndex(SelectedIndex, Items.Count, 1); e.SuppressKeyPress = true; }
            else if (e.KeyCode is Keys.Home or Keys.End) { SelectedIndex = e.KeyCode == Keys.Home ? 0 : Items.Count - 1; e.SuppressKeyPress = true; }
        }
        base.OnKeyDown(e);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        var g = e.Graphics; float s = PanelPalette.Scale(this); g.Clear(PanelPalette.Canvas);
        using var title = new Font("Arial Black", 27, FontStyle.Italic);
        using var count = new Font("Segoe UI", 15, FontStyle.Bold);
        TextRenderer.DrawText(g, PlaylistTitle, title, new Rectangle((int)(8 * s), (int)(4 * s), Width - (int)(16 * s), (int)(49 * s)), Enabled ? PanelPalette.Ink : PanelPalette.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, TrackCount, count, new Rectangle((int)(8 * s), (int)(53 * s), Width - (int)(16 * s), Math.Max(0, Height - (int)(54 * s))), PanelPalette.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.Top | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);
    }
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); Parent?.Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); Parent?.Invalidate(); }
    protected override void Dispose(bool disposing) { if (disposing) popup.Dispose(); base.Dispose(disposing); }
    private sealed class PlaylistMenuRenderer : ToolStripProfessionalRenderer
    {
        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            using var brush = new SolidBrush(e.Item.Selected ? Color.FromArgb(58, 40, 25) : PanelPalette.Canvas); e.Graphics.FillRectangle(brush, new Rectangle(Point.Empty, e.Item.Size));
        }
        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e) { using var pen = new Pen(PanelPalette.Line); e.Graphics.DrawRectangle(pen, 0, 0, e.ToolStrip.Width-1, e.ToolStrip.Height-1); }
    }
}

internal sealed class PanelStatusDot : Control
{
    internal PanelStatusDot() { DoubleBuffered = true; BackColor = PanelPalette.Canvas; ForeColor = PanelPalette.Green; }
    protected override void OnPaint(PaintEventArgs e) { e.Graphics.Clear(BackColor); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; float s = PanelPalette.Scale(this); using var brush = new SolidBrush(ForeColor); e.Graphics.FillEllipse(brush, 2*s, 5*s, 14*s, 14*s); }
}

internal sealed class PanelOutline : Panel
{
    internal PanelOutline() { DoubleBuffered = true; BackColor = PanelPalette.Canvas; Padding = new Padding(8); }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); float s = PanelPalette.Scale(this); e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using var path = PanelPalette.Round(new RectangleF(s, s, Width - 2 * s, Height - 2 * s), 5 * s);
        using var pen = new Pen(ContainsFocus ? PanelPalette.Orange : PanelPalette.Line, 1.2f * s); e.Graphics.DrawPath(pen, path);
    }
}

internal sealed class PanelLegend : Control
{
    internal PanelLegend() { DoubleBuffered = true; BackColor = PanelPalette.Canvas; AccessibleName = "D-pad navegar; A confirmar; B ou Escape voltar. Segure Back/View e Y para abrir no jogo."; }
    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e); float s = PanelPalette.Scale(this); var g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
        using var font = new Font("Segoe UI", 16, FontStyle.Bold); using var hint = new Font("Segoe UI", 8.5f);
        using var line = new Pen(PanelPalette.Line, 1.2f * s); g.DrawLine(line, 0, 0, Width, 0);
        using var green = new Pen(PanelPalette.Green, 2.5f * s); using var red = new Pen(PanelPalette.Red, 2.5f * s);
        float y = 17 * s, diameter = 38 * s;
        using var dpad = new GraphicsPath();
        dpad.AddPolygon(new PointF[] { new(15*s,y),new(29*s,y),new(29*s,y+13*s),new(42*s,y+13*s),new(42*s,y+27*s),new(29*s,y+27*s),new(29*s,y+40*s),new(15*s,y+40*s),new(15*s,y+27*s),new(2*s,y+27*s),new(2*s,y+13*s),new(15*s,y+13*s) });
        using var white = new Pen(PanelPalette.Ink, 1.8f*s); g.DrawPath(white, dpad);
        using var arrow = new SolidBrush(PanelPalette.Ink);
        g.FillPolygon(arrow, new PointF[] {new(18*s,y+10*s),new(26*s,y+10*s),new(22*s,y+4*s)});
        g.FillPolygon(arrow, new PointF[] {new(18*s,y+30*s),new(26*s,y+30*s),new(22*s,y+36*s)});
        g.FillPolygon(arrow, new PointF[] {new(12*s,y+16*s),new(12*s,y+24*s),new(6*s,y+20*s)});
        g.FillPolygon(arrow, new PointF[] {new(32*s,y+16*s),new(32*s,y+24*s),new(38*s,y+20*s)});
        TextRenderer.DrawText(g, "Navegar", font, new Rectangle((int)(57*s), (int)y, (int)(146 * s), (int)diameter), PanelPalette.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        g.DrawLine(line, 205*s, y, 205*s, y+diameter);
        float x = 220 * s; g.DrawEllipse(green, x, y, diameter, diameter);
        TextRenderer.DrawText(g, "A", font, new Rectangle((int)x, (int)y, (int)diameter, (int)diameter), PanelPalette.Green, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Confirmar", font, new Rectangle((int)(x + 47 * s), (int)y, (int)(145 * s), (int)diameter), PanelPalette.Ink, TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
        TextRenderer.DrawText(g, "Abrir no jogo: segure Back/View + Y por 0,6 s", hint, new Rectangle(0, (int)(61 * s), Width, (int)(20 * s)), PanelPalette.Muted, TextFormatFlags.NoPadding);
    }
}
