using CoreOne.Drawing;
using System.Drawing.Drawing2D;
using System.Runtime.CompilerServices;

namespace CoreOne.Winforms.Services.ControlStylers;

public sealed class GroupBoxStyler : ControlStyler<GroupBox>
{
    private sealed class ThemeHolder(ITheme theme)
    {
        public ITheme Theme { get; set; } = theme;
    }

    private static readonly ConditionalWeakTable<GroupBox, ThemeHolder> StyledGroups = [];

    public override int Priority => 40;

    protected override void OnApply(GroupBox control, ITheme theme)
    {
        control.BackColor = theme.Palette.CanvasBg;
        control.ForeColor = theme.Palette.TextPrimary;
        control.Font = theme.Typography.SemiBold;

        if (StyledGroups.TryGetValue(control, out var holder))
        {
            holder.Theme = theme;
        }
        else
        {
            holder = new ThemeHolder(theme);
            StyledGroups.Add(control, holder);
            control.Paint += OnGroupBoxPaint;
        }

        control.Invalidate();
    }

    private static void OnGroupBoxPaint(object? sender, PaintEventArgs e)
    {
        if (sender is not GroupBox group || !StyledGroups.TryGetValue(group, out var holder))
            return;

        var theme = holder.Theme;
        if (theme.UseSystemRendering)
            return;

        var g = e.Graphics;
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.Clear(group.BackColor);

        var textSize = TextRenderer.MeasureText(g, group.Text, group.Font);
        var borderTop = Math.Max(textSize.Height / 2, 6);
        var borderRect = new Rectangle(0, borderTop, Math.Max(1, group.Width - 1), Math.Max(1, group.Height - borderTop - 1));
        var radius = Math.Min(theme.Metrics.BorderRadius, 8);

        using var path = Drawings.RoundRect(borderRect, radius);
        using var borderPen = new Pen(theme.Palette.BorderHairline, 1f);
        g.DrawPath(borderPen, path);

        if (!string.IsNullOrEmpty(group.Text))
        {
            var textRect = new Rectangle(10, 0, textSize.Width, textSize.Height);
            using var clearBrush = new SolidBrush(group.BackColor);
            g.FillRectangle(clearBrush, textRect.X - 2, textRect.Y, textRect.Width + 4, textRect.Height);
            TextRenderer.DrawText(g, group.Text, group.Font, textRect.Location, group.ForeColor, TextFormatFlags.NoPrefix);
        }
    }
}
